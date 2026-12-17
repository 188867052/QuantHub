using Microsoft.EntityFrameworkCore;
using QuantFold.Api.Models;

namespace QuantFold.Api.Services.Sync.Jobs;

/// <summary>
/// 同步 Tushare <c>trade_cal</c>（doc_id=26，交易日历）。
/// 代理单页上限 6000 行且不回传 has_more，因此按自然年分片拉取（1990 年至今 + 下一年），
/// 结果按 (Exchange, CalDate) 幂等 upsert。北交所交易日历与上交所一致，故只取 SSE。
/// </summary>
public sealed class TradeCalSyncJob : ISyncJob
{
    private const int StartYear = 1990;

    public string JobKey => "tushare.trade_cal";
    public string ApiName => "trade_cal";
    public string DisplayName => "交易日历（Tushare trade_cal）";

    private readonly TushareClient _client;
    public TradeCalSyncJob(TushareClient client) => _client = client;

    public async Task<int> ExecuteAsync(SyncRunContext ctx, CancellationToken ct)
    {
        await ctx.InfoAsync("开始调用 Tushare trade_cal 接口（交易所 SSE，按年度分片）...");
        var connection = await ctx.Variables.GetTushareConnectionAsync(ct);
        await ctx.InfoAsync($"接口地址：{connection.BaseUrl}，单页上限：{connection.PageLimit}，超时：{connection.TimeoutSeconds}s。");

        var syncedAt = DateTime.UtcNow;
        var rows = new List<TradeCal>();
        var ranges = TushareSyncHelpers.YearRanges(StartYear, DateTime.UtcNow.Year + 1).ToList();

        foreach (var (start, end) in ranges)
        {
            var result = await _client.QueryAllAsync(ApiName, new Dictionary<string, object?>
            {
                ["exchange"] = "SSE",
                ["start_date"] = start,
                ["end_date"] = end
            }, connection, ct);

            if (result.Items.Count >= connection.PageLimit)
                await ctx.WarnAsync($"{start[..4]} 年返回 {result.Items.Count} 行，已达单页上限，数据可能被截断。");

            var idx = TushareClient.IndexFields(result.Fields);
            foreach (var item in result.Items)
            {
                var calDate = TushareClient.GetCell(item, idx, "cal_date");
                if (string.IsNullOrWhiteSpace(calDate)) continue;

                rows.Add(new TradeCal
                {
                    Exchange = TushareClient.GetCell(item, idx, "exchange") ?? "SSE",
                    CalDate = calDate,
                    IsOpen = TushareClient.GetCell(item, idx, "is_open"),
                    PretradeDate = TushareClient.GetCell(item, idx, "pretrade_date"),
                    SyncedAtUtc = syncedAt
                });
            }
        }

        await ctx.InfoAsync($"拉取完成：共 {rows.Count} 行（{ranges.Count} 个年度分片）。");
        if (rows.Count == 0)
        {
            await ctx.WarnAsync("接口返回 0 行，本次不写入数据库。");
            return 0;
        }

        await ctx.InfoAsync($"开始写入：本地现存 {await ctx.Db.TradeCals.CountAsync(ct)} 行（upsert）...");

        var (inserted, updated) = await TushareSyncHelpers.UpsertAsync(
            ctx.Db,
            ctx.Db.TradeCals,
            rows,
            r => TushareSyncHelpers.Key(r.Exchange, r.CalDate),
            e => TushareSyncHelpers.Key(e.Exchange, e.CalDate),
            r => r,
            Apply,
            ct);

        await ctx.InfoAsync($"同步完成：新增 {inserted} 行，更新 {updated} 行。");
        return inserted + updated;
    }

    private static void Apply(TradeCal target, TradeCal src)
    {
        target.IsOpen = src.IsOpen;
        target.PretradeDate = src.PretradeDate;
        target.SyncedAtUtc = src.SyncedAtUtc;
    }
}
