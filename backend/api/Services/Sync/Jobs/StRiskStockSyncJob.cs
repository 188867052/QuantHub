using Microsoft.EntityFrameworkCore;
using QuantFold.Api.Models;

namespace QuantFold.Api.Services.Sync.Jobs;

/// <summary>
/// 同步 Tushare <c>st</c>（doc_id=423，ST 风险警示板股票）。
/// 接口单次上限 1000 行且以 ts_code 维度查询历史，因此先尝试不带参数全量拉取，
/// 全量被截断（≥1000 行）或直接报错时，改为按本地股票代码分批（每批 100 个）回补。
/// 结果按 (TsCode, PubDate, ImpDate, StType) 幂等 upsert。
/// </summary>
public sealed class StRiskStockSyncJob : ISyncJob
{
    private const int BatchSize = 100;
    private const int ApiRowCap = 1000;

    public string JobKey => "tushare.st";
    public string ApiName => "st";
    public string DisplayName => "ST 风险警示板股票（Tushare st）";

    private readonly TushareClient _client;
    public StRiskStockSyncJob(TushareClient client) => _client = client;

    public async Task<int> ExecuteAsync(SyncRunContext ctx, CancellationToken ct)
    {
        await ctx.InfoAsync("开始调用 Tushare st 接口（ST 风险警示板股票）...");
        var connection = await ctx.Variables.GetTushareConnectionAsync(ct);
        await ctx.InfoAsync($"接口地址：{connection.BaseUrl}，单页上限：{connection.PageLimit}，超时：{connection.TimeoutSeconds}s。");

        var syncedAt = DateTime.UtcNow;
        var rows = new List<StRiskStock>();
        var needBatches = false;

        // 1) 先试全量；被截断或接口要求按代码查询时，走分批回补。
        try
        {
            var probe = await _client.QueryAllAsync(ApiName, new Dictionary<string, object?>(), connection, ct);
            AppendRows(probe.Fields, probe.Items, rows, syncedAt);
            needBatches = rows.Count >= ApiRowCap;
            await ctx.InfoAsync(needBatches
                ? $"全量拉取返回 {rows.Count} 行，已达接口单次上限，改为按股票代码分批回补。"
                : $"全量拉取返回 {rows.Count} 行。");
        }
        catch (Exception ex)
        {
            await ctx.WarnAsync($"全量拉取失败（{ex.Message}），改为按股票代码分批回补。");
            needBatches = true;
        }

        // 2) 按本地股票代码分批回补。
        if (needBatches)
        {
            var codes = await ctx.Db.StockBasics.AsNoTracking().Select(x => x.TsCode).ToListAsync(ct);
            if (codes.Count == 0)
            {
                await ctx.WarnAsync("本地股票基础信息为空，无法分批回补。请先执行「股票基础信息」同步。");
            }
            else
            {
                var batches = TushareSyncHelpers.CodeBatches(codes, BatchSize).ToList();
                await ctx.InfoAsync($"按代码分批回补：共 {codes.Count} 个代码，{batches.Count} 批（每批最多 {BatchSize} 个）。");

                var failed = 0;
                foreach (var batch in batches)
                {
                    try
                    {
                        var result = await _client.QueryAllAsync(ApiName, new Dictionary<string, object?>
                        {
                            ["ts_code"] = batch
                        }, connection, ct);
                        AppendRows(result.Fields, result.Items, rows, syncedAt);
                    }
                    catch (Exception ex)
                    {
                        failed++;
                        await ctx.WarnAsync($"批次拉取失败（跳过）：{ex.Message}");
                    }

                    await Task.Delay(300, ct);
                }

                if (failed > 0)
                    await ctx.WarnAsync($"{failed}/{batches.Count} 个批次拉取失败，其余批次已写入。");
                if (failed == batches.Count)
                    throw new InvalidOperationException("所有批次的 st 接口调用均失败。");
            }
        }

        await ctx.InfoAsync($"拉取完成：共 {rows.Count} 行。");
        if (rows.Count == 0)
        {
            await ctx.WarnAsync("接口返回 0 行，本次不写入数据库。");
            return 0;
        }

        await ctx.InfoAsync($"开始写入：本地现存 {await ctx.Db.StRiskStocks.CountAsync(ct)} 行（upsert）...");

        var (inserted, updated) = await TushareSyncHelpers.UpsertAsync(
            ctx.Db,
            ctx.Db.StRiskStocks,
            rows,
            r => TushareSyncHelpers.Key(r.TsCode, r.PubDate, r.ImpDate, r.StType),
            e => TushareSyncHelpers.Key(e.TsCode, e.PubDate, e.ImpDate, e.StType),
            r => r,
            Apply,
            ct);

        await ctx.InfoAsync($"同步完成：新增 {inserted} 行，更新 {updated} 行。");
        return inserted + updated;
    }

    private static void AppendRows(string[] fields, List<object?[]> items, List<StRiskStock> rows, DateTime syncedAt)
    {
        var idx = TushareClient.IndexFields(fields);
        foreach (var item in items)
        {
            var tsCode = TushareClient.GetCell(item, idx, "ts_code");
            if (string.IsNullOrWhiteSpace(tsCode)) continue;

            rows.Add(new StRiskStock
            {
                TsCode = tsCode,
                PubDate = TushareClient.GetCell(item, idx, "pub_date") ?? string.Empty,
                ImpDate = TushareClient.GetCell(item, idx, "imp_date") ?? string.Empty,
                StType = TushareClient.GetCell(item, idx, "st_type") ?? string.Empty,
                Name = TushareClient.GetCell(item, idx, "name"),
                StReason = TushareClient.GetCell(item, idx, "st_reason"),
                StExplain = TushareClient.GetCell(item, idx, "st_explain"),
                SyncedAtUtc = syncedAt
            });
        }
    }

    private static void Apply(StRiskStock target, StRiskStock src)
    {
        target.Name = src.Name;
        target.StReason = src.StReason;
        target.StExplain = src.StExplain;
        target.SyncedAtUtc = src.SyncedAtUtc;
    }
}
