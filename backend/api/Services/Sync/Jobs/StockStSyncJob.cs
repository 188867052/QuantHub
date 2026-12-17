using Microsoft.EntityFrameworkCore;
using QuantFold.Api.Models;

namespace QuantFold.Api.Services.Sync.Jobs;

/// <summary>
/// 同步 Tushare <c>stock_st</c>（doc_id=397，ST 股票列表）。
/// 按交易日逐日拉取最近 10 个自然日（单次上限 1000 行），按 (TsCode, TradeDate) 幂等 upsert。
/// </summary>
public sealed class StockStSyncJob : ISyncJob
{
    private const int RecentDays = 10;

    public string JobKey => "tushare.stock_st";
    public string ApiName => "stock_st";
    public string DisplayName => "ST 股票列表（Tushare stock_st）";

    private readonly TushareClient _client;
    public StockStSyncJob(TushareClient client) => _client = client;

    public async Task<int> ExecuteAsync(SyncRunContext ctx, CancellationToken ct)
    {
        await ctx.InfoAsync($"开始调用 Tushare stock_st 接口（最近 {RecentDays} 个自然日，逐日拉取）...");
        var connection = await ctx.Variables.GetTushareConnectionAsync(ct);
        await ctx.InfoAsync($"接口地址：{connection.BaseUrl}，单页上限：{connection.PageLimit}，超时：{connection.TimeoutSeconds}s。");

        var syncedAt = DateTime.UtcNow;
        var dates = TushareSyncHelpers.RecentDates(RecentDays);
        var rows = new List<StockSt>();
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

                rows.Add(new StockSt
                {
                    TsCode = tsCode,
                    TradeDate = TushareClient.GetCell(item, idx, "trade_date") ?? date,
                    Name = TushareClient.GetCell(item, idx, "name"),
                    Type = TushareClient.GetCell(item, idx, "type"),
                    TypeName = TushareClient.GetCell(item, idx, "type_name"),
                    SyncedAtUtc = syncedAt
                });
            }
        }

        await ctx.InfoAsync($"拉取完成：{hitDays}/{dates.Count} 个交易日有数据，共 {rows.Count} 行。");
        if (rows.Count == 0)
        {
            await ctx.WarnAsync("接口返回 0 行，本次不写入数据库。");
            return 0;
        }

        await ctx.InfoAsync($"开始写入：本地现存 {await ctx.Db.StockSts.CountAsync(ct)} 行（upsert）...");

        var (inserted, updated) = await TushareSyncHelpers.UpsertAsync(
            ctx.Db,
            ctx.Db.StockSts.Where(x => dates.Contains(x.TradeDate)),
            rows,
            r => TushareSyncHelpers.Key(r.TsCode, r.TradeDate),
            e => TushareSyncHelpers.Key(e.TsCode, e.TradeDate),
            r => r,
            Apply,
            ct);

        await ctx.InfoAsync($"同步完成：新增 {inserted} 行，更新 {updated} 行。");
        return inserted + updated;
    }

    private static void Apply(StockSt target, StockSt src)
    {
        target.Name = src.Name;
        target.Type = src.Type;
        target.TypeName = src.TypeName;
        target.SyncedAtUtc = src.SyncedAtUtc;
    }
}
