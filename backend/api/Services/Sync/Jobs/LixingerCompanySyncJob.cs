using Microsoft.EntityFrameworkCore;
using QuantFold.Api.Models;

namespace QuantFold.Api.Services.Sync.Jobs;

/// <summary>
/// 同步理杏仁「股票信息 API」(cn/company) — A 股公司基础信息。
/// 每页 500 行分页拉取全量，按 stockCode 幂等 upsert；只插入/更新，不删除本地存量。
/// </summary>
public sealed class LixingerCompanySyncJob : ISyncJob
{
    public string JobKey => "lixinger.cn_company";
    public string ApiName => "cn/company（理杏仁）";
    public string DisplayName => "A 股公司基础信息（理杏仁 cn/company）";

    private readonly LixingerClient _client;
    public LixingerCompanySyncJob(LixingerClient client) => _client = client;

    public async Task<int> ExecuteAsync(SyncRunContext ctx, CancellationToken ct)
    {
        await ctx.InfoAsync("开始同步理杏仁 cn/company（A 股公司基础信息）...");
        var connection = await ctx.Variables.GetLixingerConnectionAsync(ct);
        await ctx.InfoAsync($"接口地址：{connection.BaseUrl}，每页 {LixingerClient.PageSize} 行，超时：{connection.TimeoutSeconds}s。");

        var syncedAt = DateTime.UtcNow;
        var rows = new List<LixingerCompany>();
        var seen = new HashSet<string>(StringComparer.Ordinal);
        var page = 0;

        var collected = await _client.QueryAllCompaniesAsync(connection, async (pulledPage, pulledRows) =>
        {
            page = pulledPage;
            await ctx.InfoAsync($"第 {pulledPage} 页：拉取 {pulledRows} 行。");
        }, ct);

        foreach (var item in collected)
        {
            if (string.IsNullOrWhiteSpace(item.StockCode)) continue;
            if (!seen.Add(item.StockCode)) continue;
            rows.Add(new LixingerCompany
            {
                StockCode = item.StockCode,
                Name = item.Name,
                Market = item.Market,
                Exchange = item.Exchange,
                AreaCode = item.AreaCode,
                FsTableType = item.FsTableType,
                IpoDate = item.IpoDate,
                MutualMarketFlag = item.MutualMarketFlag,
                MarginTradingFlag = item.MarginTradingFlag,
                MutualMarkets = item.MutualMarkets,
                SyncedAtUtc = syncedAt
            });
        }

        await ctx.InfoAsync($"拉取完成：共 {page} 页，去重后 {rows.Count} 行。");
        if (rows.Count == 0)
        {
            await ctx.WarnAsync("接口返回 0 行，本次不写入数据库。");
            return 0;
        }

        await ctx.InfoAsync($"开始写入：本地现存 {await ctx.Db.LixingerCompanies.CountAsync(ct)} 行（upsert）...");
        var (inserted, updated) = await TushareSyncHelpers.UpsertAsync(
            ctx.Db,
            ctx.Db.LixingerCompanies,
            rows,
            r => TushareSyncHelpers.Key(r.StockCode),
            e => TushareSyncHelpers.Key(e.StockCode),
            r => r,
            Apply,
            ct);

        await ctx.InfoAsync($"同步完成：新增 {inserted} 行，更新 {updated} 行。");
        return inserted + updated;
    }

    private static void Apply(LixingerCompany target, LixingerCompany src)
    {
        target.Name = src.Name;
        target.Market = src.Market;
        target.Exchange = src.Exchange;
        target.AreaCode = src.AreaCode;
        target.FsTableType = src.FsTableType;
        target.IpoDate = src.IpoDate;
        target.MutualMarketFlag = src.MutualMarketFlag;
        target.MarginTradingFlag = src.MarginTradingFlag;
        target.MutualMarkets = src.MutualMarkets;
        target.SyncedAtUtc = src.SyncedAtUtc;
    }
}
