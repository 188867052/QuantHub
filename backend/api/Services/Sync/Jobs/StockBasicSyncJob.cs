using Microsoft.EntityFrameworkCore;
using QuantFold.Api.Models;

namespace QuantFold.Api.Services.Sync.Jobs;

/// <summary>
/// Syncs Tushare <c>stock_basic</c> (doc_id=25) — basic info for every A-share instrument.
/// Strategy: idempotent upsert (insert new ts_code, update existing). Existing rows are never
/// deleted, so upstream removals are retained locally; this keeps the write non-destructive.
/// </summary>
public sealed class StockBasicSyncJob : ISyncJob
{
    public string JobKey => "tushare.stock_basic";
    public string ApiName => "stock_basic";
    public string DisplayName => "股票基础信息（Tushare stock_basic）";

    private readonly TushareClient _client;
    public StockBasicSyncJob(TushareClient client) => _client = client;

    public async Task<int> ExecuteAsync(SyncRunContext ctx, CancellationToken ct)
    {
        await ctx.InfoAsync("开始调用 Tushare stock_basic 接口...");

        var connection = await ctx.Variables.GetTushareConnectionAsync(ct);
        await ctx.InfoAsync($"接口地址：{connection.BaseUrl}，单页上限：{connection.PageLimit}，超时：{connection.TimeoutSeconds}s。");

        var result = await _client.QueryAllAsync(ApiName, new Dictionary<string, object?>(), connection, ct);
        await ctx.InfoAsync($"拉取完成：共 {result.Items.Count} 行，{result.Fields.Length} 个字段（接口上报 total={result.TotalCount}）。");

        if (result.Items.Count == 0)
        {
            await ctx.WarnAsync("接口返回 0 行，本次不写入数据库。");
            return 0;
        }

        var idx = TushareClient.IndexFields(result.Fields);
        var syncedAt = DateTime.UtcNow;
        var rows = new List<StockBasic>(result.Items.Count);
        var skipped = 0;

        foreach (var item in result.Items)
        {
            var tsCode = TushareClient.GetCell(item, idx, "ts_code");
            if (string.IsNullOrWhiteSpace(tsCode))
            {
                skipped++;
                continue;
            }

            rows.Add(new StockBasic
            {
                TsCode = tsCode,
                Symbol = TushareClient.GetCell(item, idx, "symbol"),
                Name = TushareClient.GetCell(item, idx, "name"),
                Area = TushareClient.GetCell(item, idx, "area"),
                Industry = TushareClient.GetCell(item, idx, "industry"),
                Fullname = TushareClient.GetCell(item, idx, "fullname"),
                Enname = TushareClient.GetCell(item, idx, "enname"),
                Cnspell = TushareClient.GetCell(item, idx, "cnspell"),
                Market = TushareClient.GetCell(item, idx, "market"),
                Exchange = TushareClient.GetCell(item, idx, "exchange"),
                CurrType = TushareClient.GetCell(item, idx, "curr_type"),
                ListStatus = TushareClient.GetCell(item, idx, "list_status"),
                ListDate = TushareClient.GetCell(item, idx, "list_date"),
                DelistDate = TushareClient.GetCell(item, idx, "delist_date"),
                IsHs = TushareClient.GetCell(item, idx, "is_hs"),
                ActName = TushareClient.GetCell(item, idx, "act_name"),
                ActEntType = TushareClient.GetCell(item, idx, "act_ent_type"),
                SyncedAtUtc = syncedAt
            });
        }

        if (skipped > 0)
            await ctx.WarnAsync($"跳过 {skipped} 行无 ts_code 的记录。");

        await ctx.InfoAsync($"开始写入：本地现存 {await ctx.Db.StockBasics.CountAsync(ct)} 行，本次处理 {rows.Count} 行（upsert）...");

        var existing = await ctx.Db.StockBasics.ToDictionaryAsync(x => x.TsCode, ct);
        var inserted = 0;
        var updated = 0;
        foreach (var sb in rows)
        {
            if (existing.TryGetValue(sb.TsCode, out var cur))
            {
                Apply(cur, sb);
                updated++;
            }
            else
            {
                ctx.Db.StockBasics.Add(sb);
                inserted++;
            }
        }
        await ctx.Db.SaveChangesAsync(ct);

        await ctx.InfoAsync($"同步完成：新增 {inserted} 行，更新 {updated} 行。");
        return inserted + updated;
    }

    private static void Apply(StockBasic target, StockBasic src)
    {
        target.Symbol = src.Symbol;
        target.Name = src.Name;
        target.Area = src.Area;
        target.Industry = src.Industry;
        target.Fullname = src.Fullname;
        target.Enname = src.Enname;
        target.Cnspell = src.Cnspell;
        target.Market = src.Market;
        target.Exchange = src.Exchange;
        target.CurrType = src.CurrType;
        target.ListStatus = src.ListStatus;
        target.ListDate = src.ListDate;
        target.DelistDate = src.DelistDate;
        target.IsHs = src.IsHs;
        target.ActName = src.ActName;
        target.ActEntType = src.ActEntType;
        target.SyncedAtUtc = src.SyncedAtUtc;
    }
}
