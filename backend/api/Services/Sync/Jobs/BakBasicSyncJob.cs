using Microsoft.EntityFrameworkCore;
using QuantFold.Api.Models;

namespace QuantFold.Api.Services.Sync.Jobs;

/// <summary>
/// 同步 Tushare <c>bak_basic</c>（doc_id=262，股票历史列表）。
/// 接口按 trade_date 返回全市场快照（单次上限 7000 行），故只回补最近 10 个自然日，
/// 按 (TradeDate, TsCode) 幂等 upsert。
/// </summary>
public sealed class BakBasicSyncJob : ISyncJob
{
    private const int RecentDays = 10;

    public string JobKey => "tushare.bak_basic";
    public string ApiName => "bak_basic";
    public string DisplayName => "股票历史列表（Tushare bak_basic）";

    private readonly TushareClient _client;
    public BakBasicSyncJob(TushareClient client) => _client = client;

    public async Task<int> ExecuteAsync(SyncRunContext ctx, CancellationToken ct)
    {
        await ctx.InfoAsync($"开始调用 Tushare bak_basic 接口（最近 {RecentDays} 个自然日，逐日拉取）...");
        var connection = await ctx.Variables.GetTushareConnectionAsync(ct);
        await ctx.InfoAsync($"接口地址：{connection.BaseUrl}，单页上限：{connection.PageLimit}，超时：{connection.TimeoutSeconds}s。");

        var syncedAt = DateTime.UtcNow;
        var dates = TushareSyncHelpers.RecentDates(RecentDays);
        var rows = new List<BakBasic>();
        var hitDays = 0;

        foreach (var date in dates)
        {
            var result = await _client.QueryAllAsync(ApiName, new Dictionary<string, object?>
            {
                ["trade_date"] = date
            }, connection, ct);

            if (result.Items.Count == 0) continue;
            hitDays++;

            if (result.Items.Count >= connection.PageLimit)
                await ctx.WarnAsync($"{date} 返回 {result.Items.Count} 行，已达单页上限，数据可能被截断。");

            var idx = TushareClient.IndexFields(result.Fields);
            foreach (var item in result.Items)
            {
                var tsCode = TushareClient.GetCell(item, idx, "ts_code");
                if (string.IsNullOrWhiteSpace(tsCode)) continue;

                rows.Add(new BakBasic
                {
                    TradeDate = TushareClient.GetCell(item, idx, "trade_date") ?? date,
                    TsCode = tsCode,
                    Name = TushareClient.GetCell(item, idx, "name"),
                    Industry = TushareClient.GetCell(item, idx, "industry"),
                    Area = TushareClient.GetCell(item, idx, "area"),
                    Pe = TushareSyncHelpers.ParseDouble(TushareClient.GetCell(item, idx, "pe")),
                    FloatShare = TushareSyncHelpers.ParseDouble(TushareClient.GetCell(item, idx, "float_share")),
                    TotalShare = TushareSyncHelpers.ParseDouble(TushareClient.GetCell(item, idx, "total_share")),
                    TotalAssets = TushareSyncHelpers.ParseDouble(TushareClient.GetCell(item, idx, "total_assets")),
                    LiquidAssets = TushareSyncHelpers.ParseDouble(TushareClient.GetCell(item, idx, "liquid_assets")),
                    FixedAssets = TushareSyncHelpers.ParseDouble(TushareClient.GetCell(item, idx, "fixed_assets")),
                    Reserved = TushareSyncHelpers.ParseDouble(TushareClient.GetCell(item, idx, "reserved")),
                    ReservedPershare = TushareSyncHelpers.ParseDouble(TushareClient.GetCell(item, idx, "reserved_pershare")),
                    Eps = TushareSyncHelpers.ParseDouble(TushareClient.GetCell(item, idx, "eps")),
                    Bvps = TushareSyncHelpers.ParseDouble(TushareClient.GetCell(item, idx, "bvps")),
                    Pb = TushareSyncHelpers.ParseDouble(TushareClient.GetCell(item, idx, "pb")),
                    ListDate = TushareClient.GetCell(item, idx, "list_date"),
                    Undp = TushareSyncHelpers.ParseDouble(TushareClient.GetCell(item, idx, "undp")),
                    PerUndp = TushareSyncHelpers.ParseDouble(TushareClient.GetCell(item, idx, "per_undp")),
                    RevYoy = TushareSyncHelpers.ParseDouble(TushareClient.GetCell(item, idx, "rev_yoy")),
                    ProfitYoy = TushareSyncHelpers.ParseDouble(TushareClient.GetCell(item, idx, "profit_yoy")),
                    Gpr = TushareSyncHelpers.ParseDouble(TushareClient.GetCell(item, idx, "gpr")),
                    Npr = TushareSyncHelpers.ParseDouble(TushareClient.GetCell(item, idx, "npr")),
                    HolderNum = TushareSyncHelpers.ParseInt(TushareClient.GetCell(item, idx, "holder_num")),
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

        await ctx.InfoAsync($"开始写入：本地现存 {await ctx.Db.BakBasics.CountAsync(ct)} 行（upsert）...");

        var (inserted, updated) = await TushareSyncHelpers.UpsertAsync(
            ctx.Db,
            ctx.Db.BakBasics.Where(x => dates.Contains(x.TradeDate)),
            rows,
            r => TushareSyncHelpers.Key(r.TradeDate, r.TsCode),
            e => TushareSyncHelpers.Key(e.TradeDate, e.TsCode),
            r => r,
            Apply,
            ct);

        await ctx.InfoAsync($"同步完成：新增 {inserted} 行，更新 {updated} 行。");
        return inserted + updated;
    }

    private static void Apply(BakBasic target, BakBasic src)
    {
        target.Name = src.Name;
        target.Industry = src.Industry;
        target.Area = src.Area;
        target.Pe = src.Pe;
        target.FloatShare = src.FloatShare;
        target.TotalShare = src.TotalShare;
        target.TotalAssets = src.TotalAssets;
        target.LiquidAssets = src.LiquidAssets;
        target.FixedAssets = src.FixedAssets;
        target.Reserved = src.Reserved;
        target.ReservedPershare = src.ReservedPershare;
        target.Eps = src.Eps;
        target.Bvps = src.Bvps;
        target.Pb = src.Pb;
        target.ListDate = src.ListDate;
        target.Undp = src.Undp;
        target.PerUndp = src.PerUndp;
        target.RevYoy = src.RevYoy;
        target.ProfitYoy = src.ProfitYoy;
        target.Gpr = src.Gpr;
        target.Npr = src.Npr;
        target.HolderNum = src.HolderNum;
        target.SyncedAtUtc = src.SyncedAtUtc;
    }
}
