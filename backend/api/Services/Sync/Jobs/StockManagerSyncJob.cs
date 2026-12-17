using Microsoft.EntityFrameworkCore;
using QuantFold.Api.Models;

namespace QuantFold.Api.Services.Sync.Jobs;

/// <summary>
/// 同步 Tushare <c>stk_managers</c>（doc_id=193，上市公司管理层）。
/// 接口需按 ts_code 查询，故遍历本地股票基础信息、每批 100 个代码分批拉取，
/// 每批按 (TsCode, AnnDate, Name, Title, BeginDate) 幂等 upsert。
/// </summary>
public sealed class StockManagerSyncJob : ISyncJob
{
    private const int BatchSize = 100;

    public string JobKey => "tushare.stk_managers";
    public string ApiName => "stk_managers";
    public string DisplayName => "上市公司管理层（Tushare stk_managers）";

    private readonly TushareClient _client;
    public StockManagerSyncJob(TushareClient client) => _client = client;

    public async Task<int> ExecuteAsync(SyncRunContext ctx, CancellationToken ct)
    {
        await ctx.InfoAsync("开始调用 Tushare stk_managers 接口（按股票代码分批）...");
        var connection = await ctx.Variables.GetTushareConnectionAsync(ct);
        await ctx.InfoAsync($"接口地址：{connection.BaseUrl}，单页上限：{connection.PageLimit}，超时：{connection.TimeoutSeconds}s。");

        var codes = await ctx.Db.StockBasics.AsNoTracking().Select(x => x.TsCode).ToListAsync(ct);
        if (codes.Count == 0)
        {
            await ctx.WarnAsync("本地股票基础信息为空，无法拉取管理层数据。请先执行「股票基础信息」同步。");
            return 0;
        }

        var batches = TushareSyncHelpers.CodeBatches(codes, BatchSize).ToList();
        await ctx.InfoAsync($"共 {codes.Count} 个代码，{batches.Count} 批（每批最多 {BatchSize} 个）。");

        var syncedAt = DateTime.UtcNow;
        var inserted = 0;
        var updated = 0;
        var fetched = 0;
        var failed = 0;

        foreach (var batch in batches)
        {
            var codeList = batch.Split(',');
            try
            {
                var result = await _client.QueryAllAsync(ApiName, new Dictionary<string, object?>
                {
                    ["ts_code"] = batch
                }, connection, ct);

                var idx = TushareClient.IndexFields(result.Fields);
                var rows = new List<StockManager>(result.Items.Count);
                foreach (var item in result.Items)
                {
                    var tsCode = TushareClient.GetCell(item, idx, "ts_code");
                    if (string.IsNullOrWhiteSpace(tsCode)) continue;

                    rows.Add(new StockManager
                    {
                        TsCode = tsCode,
                        AnnDate = TushareClient.GetCell(item, idx, "ann_date") ?? string.Empty,
                        Name = TushareClient.GetCell(item, idx, "name") ?? string.Empty,
                        Title = TushareClient.GetCell(item, idx, "title") ?? string.Empty,
                        BeginDate = TushareClient.GetCell(item, idx, "begin_date") ?? string.Empty,
                        Gender = TushareClient.GetCell(item, idx, "gender"),
                        Lev = TushareClient.GetCell(item, idx, "lev"),
                        Edu = TushareClient.GetCell(item, idx, "edu"),
                        National = TushareClient.GetCell(item, idx, "national"),
                        Birthday = TushareClient.GetCell(item, idx, "birthday"),
                        EndDate = TushareClient.GetCell(item, idx, "end_date"),
                        Resume = TushareClient.GetCell(item, idx, "resume"),
                        SyncedAtUtc = syncedAt
                    });
                }

                fetched += rows.Count;
                if (rows.Count > 0)
                {
                    var stats = await TushareSyncHelpers.UpsertAsync(
                        ctx.Db,
                        ctx.Db.StockManagers.Where(x => codeList.Contains(x.TsCode)),
                        rows,
                        r => TushareSyncHelpers.Key(r.TsCode, r.AnnDate, r.Name, r.Title, r.BeginDate),
                        e => TushareSyncHelpers.Key(e.TsCode, e.AnnDate, e.Name, e.Title, e.BeginDate),
                        r => r,
                        Apply,
                        ct);
                    inserted += stats.Inserted;
                    updated += stats.Updated;
                }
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
            throw new InvalidOperationException("所有批次的 stk_managers 接口调用均失败。");

        await ctx.InfoAsync($"同步完成：拉取 {fetched} 行，新增 {inserted} 行，更新 {updated} 行。");
        return inserted + updated;
    }

    private static void Apply(StockManager target, StockManager src)
    {
        target.Gender = src.Gender;
        target.Lev = src.Lev;
        target.Edu = src.Edu;
        target.National = src.National;
        target.Birthday = src.Birthday;
        target.EndDate = src.EndDate;
        target.Resume = src.Resume;
        target.SyncedAtUtc = src.SyncedAtUtc;
    }
}
