using Microsoft.EntityFrameworkCore;
using QuantFold.Api.Models;

namespace QuantFold.Api.Services.Sync.Jobs;

/// <summary>
/// 同步 Tushare <c>stk_premarket</c>（doc_id=329，每日股本·盘前）。
/// 该接口需单独开通「盘前股本」权限；按交易日逐日拉取最近 10 个自然日，
/// 结果按 (TradeDate, TsCode) 幂等 upsert。
/// </summary>
public sealed class StockPremarketSyncJob : ISyncJob
{
    private const int RecentDays = 10;

    public string JobKey => "tushare.stk_premarket";
    public string ApiName => "stk_premarket";
    public string DisplayName => "每日股本·盘前（Tushare stk_premarket）";

    private readonly TushareClient _client;
    public StockPremarketSyncJob(TushareClient client) => _client = client;

    public async Task<int> ExecuteAsync(SyncRunContext ctx, CancellationToken ct)
    {
        await ctx.InfoAsync($"开始调用 Tushare stk_premarket 接口（最近 {RecentDays} 个自然日，逐日拉取）...");
        var connection = await ctx.Variables.GetTushareConnectionAsync(ct);
        await ctx.InfoAsync($"接口地址：{connection.BaseUrl}，单页上限：{connection.PageLimit}，超时：{connection.TimeoutSeconds}s。");

        var syncedAt = DateTime.UtcNow;
        var dates = TushareSyncHelpers.RecentDates(RecentDays);
        var rows = new List<StockPremarket>();
        var hitDays = 0;

        foreach (var date in dates)
        {
            var result = await _client.QueryAllAsync(ApiName, new Dictionary<string, object?>
            {
                ["trade_date"] = date
            }, connection, ct);

            if (result.Items.Count == 0) continue;
            hitDays++;

            var idx = TushareClient.IndexFields(result.Fields);
            foreach (var item in result.Items)
            {
                var tsCode = TushareClient.GetCell(item, idx, "ts_code");
                if (string.IsNullOrWhiteSpace(tsCode)) continue;

                rows.Add(new StockPremarket
                {
                    TradeDate = TushareClient.GetCell(item, idx, "trade_date") ?? date,
                    TsCode = tsCode,
                    TotalShare = TushareSyncHelpers.ParseDouble(TushareClient.GetCell(item, idx, "total_share")),
                    FloatShare = TushareSyncHelpers.ParseDouble(TushareClient.GetCell(item, idx, "float_share")),
                    PreClose = TushareSyncHelpers.ParseDouble(TushareClient.GetCell(item, idx, "pre_close")),
                    UpLimit = TushareSyncHelpers.ParseDouble(TushareClient.GetCell(item, idx, "up_limit")),
                    DownLimit = TushareSyncHelpers.ParseDouble(TushareClient.GetCell(item, idx, "down_limit")),
                    SyncedAtUtc = syncedAt
                });
            }
        }

        await ctx.InfoAsync($"拉取完成：{hitDays}/{dates.Count} 个交易日有数据，共 {rows.Count} 行。");
        if (rows.Count == 0)
        {
            await ctx.WarnAsync("接口返回 0 行（可能尚未开通「盘前股本」权限），本次不写入数据库。");
            return 0;
        }

        await ctx.InfoAsync($"开始写入：本地现存 {await ctx.Db.StockPremarkets.CountAsync(ct)} 行（upsert）...");

        var (inserted, updated) = await TushareSyncHelpers.UpsertAsync(
            ctx.Db,
            ctx.Db.StockPremarkets.Where(x => dates.Contains(x.TradeDate)),
            rows,
            r => TushareSyncHelpers.Key(r.TradeDate, r.TsCode),
            e => TushareSyncHelpers.Key(e.TradeDate, e.TsCode),
            r => r,
            Apply,
            ct);

        await ctx.InfoAsync($"同步完成：新增 {inserted} 行，更新 {updated} 行。");
        return inserted + updated;
    }

    private static void Apply(StockPremarket target, StockPremarket src)
    {
        target.TotalShare = src.TotalShare;
        target.FloatShare = src.FloatShare;
        target.PreClose = src.PreClose;
        target.UpLimit = src.UpLimit;
        target.DownLimit = src.DownLimit;
        target.SyncedAtUtc = src.SyncedAtUtc;
    }
}
