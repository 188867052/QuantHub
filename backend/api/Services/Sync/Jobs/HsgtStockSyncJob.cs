using Microsoft.EntityFrameworkCore;
using QuantFold.Api.Models;

namespace QuantFold.Api.Services.Sync.Jobs;

/// <summary>
/// 同步 Tushare <c>stock_hsgt</c>（doc_id=398，沪深港通股票列表）。
/// 需按 type 分别取（深股通/港股通深/沪股通/港股通沪），每种类型逐日拉取最近 10 个自然日，
/// 按 (TsCode, TradeDate, Type) 幂等 upsert。接口数据自 20250812 起。
/// </summary>
public sealed class HsgtStockSyncJob : ISyncJob
{
    private const int RecentDays = 10;
    private static readonly string[] Types = { "HK_SZ", "SZ_HK", "HK_SH", "SH_HK" };

    public string JobKey => "tushare.stock_hsgt";
    public string ApiName => "stock_hsgt";
    public string DisplayName => "沪深港通股票列表（Tushare stock_hsgt）";

    private readonly TushareClient _client;
    public HsgtStockSyncJob(TushareClient client) => _client = client;

    public async Task<int> ExecuteAsync(SyncRunContext ctx, CancellationToken ct)
    {
        await ctx.InfoAsync($"开始调用 Tushare stock_hsgt 接口（{Types.Length} 种类型 × 最近 {RecentDays} 个自然日）...");
        var connection = await ctx.Variables.GetTushareConnectionAsync(ct);
        await ctx.InfoAsync($"接口地址：{connection.BaseUrl}，单页上限：{connection.PageLimit}，超时：{connection.TimeoutSeconds}s。");

        var syncedAt = DateTime.UtcNow;
        var dates = TushareSyncHelpers.RecentDates(RecentDays);
        var rows = new List<HsgtStock>();

        foreach (var type in Types)
        {
            var before = rows.Count;
            foreach (var date in dates)
            {
                var result = await _client.QueryAllAsync(ApiName, new Dictionary<string, object?>
                {
                    ["type"] = type,
                    ["trade_date"] = date
                }, connection, ct);

                if (result.Items.Count == 0) continue;

                var idx = TushareClient.IndexFields(result.Fields);
                foreach (var item in result.Items)
                {
                    var tsCode = TushareClient.GetCell(item, idx, "ts_code");
                    if (string.IsNullOrWhiteSpace(tsCode)) continue;

                    rows.Add(new HsgtStock
                    {
                        TsCode = tsCode,
                        TradeDate = TushareClient.GetCell(item, idx, "trade_date") ?? date,
                        Type = TushareClient.GetCell(item, idx, "type") ?? type,
                        Name = TushareClient.GetCell(item, idx, "name"),
                        TypeName = TushareClient.GetCell(item, idx, "type_name"),
                        SyncedAtUtc = syncedAt
                    });
                }
            }

            await ctx.InfoAsync($"{type}：拉取 {rows.Count - before} 行。");
        }

        await ctx.InfoAsync($"拉取完成：共 {rows.Count} 行。");
        if (rows.Count == 0)
        {
            await ctx.WarnAsync("接口返回 0 行，本次不写入数据库。");
            return 0;
        }

        await ctx.InfoAsync($"开始写入：本地现存 {await ctx.Db.HsgtStocks.CountAsync(ct)} 行（upsert）...");

        var (inserted, updated) = await TushareSyncHelpers.UpsertAsync(
            ctx.Db,
            ctx.Db.HsgtStocks.Where(x => dates.Contains(x.TradeDate)),
            rows,
            r => TushareSyncHelpers.Key(r.TsCode, r.TradeDate, r.Type),
            e => TushareSyncHelpers.Key(e.TsCode, e.TradeDate, e.Type),
            r => r,
            Apply,
            ct);

        await ctx.InfoAsync($"同步完成：新增 {inserted} 行，更新 {updated} 行。");
        return inserted + updated;
    }

    private static void Apply(HsgtStock target, HsgtStock src)
    {
        target.Name = src.Name;
        target.TypeName = src.TypeName;
        target.SyncedAtUtc = src.SyncedAtUtc;
    }
}
