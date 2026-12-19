using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using QuantFold.Api.Models;

namespace QuantFold.Api.Services.Sync.Jobs;

/// <summary>
/// 同步理杏仁「美股指数跟踪基金」(us/index/tracking-fund)。
/// 遍历本地已同步的指数代码，逐个拉取其跟踪基金，按 (指数, 基金) 复合主键幂等 upsert。
/// 依赖「美股指数基础信息」任务先跑过一次；若指数表为空则给出提示并返回 0。
/// </summary>
public sealed class LixingerUsIndexTrackingFundSyncJob : ISyncJob
{
    public string JobKey => "lixinger.us_index_tracking_fund";
    public string ApiName => "us/index/tracking-fund（理杏仁）";
    public string DisplayName => "美股指数跟踪基金（理杏仁 tracking-fund）";

    private readonly LixingerClient _client;
    public LixingerUsIndexTrackingFundSyncJob(LixingerClient client) => _client = client;

    public async Task<int> ExecuteAsync(SyncRunContext ctx, CancellationToken ct)
    {
        await ctx.InfoAsync("开始同步理杏仁 us/index/tracking-fund（美股指数跟踪基金）...");
        var connection = await ctx.Variables.GetLixingerConnectionAsync(ct);

        var indexCodes = await ctx.Db.LixingerUsIndexes
            .AsNoTracking()
            .Select(i => i.StockCode)
            .Where(c => c != null && c != "")
            .ToListAsync(ct);

        if (indexCodes.Count == 0)
        {
            await ctx.WarnAsync("本地指数表为空，请先运行「美股指数基础信息」同步任务，再运行本任务。");
            return 0;
        }

        await ctx.InfoAsync($"待处理指数 {indexCodes.Count} 个：{string.Join(", ", indexCodes)}");

        var syncedAt = DateTime.UtcNow;
        var rows = new List<LixingerUsIndexTrackingFund>();
        foreach (var indexCode in indexCodes)
        {
            var (_, rawRows) = await _client.QueryAsync(
                connection,
                "us/index/tracking-fund",
                new Dictionary<string, object?> { ["stockCode"] = indexCode },
                ct);

            var count = 0;
            foreach (var e in rawRows)
            {
                var fundCode = LixingerUsIndexSyncJob.Str(e, "stockCode");
                if (string.IsNullOrWhiteSpace(fundCode)) continue;
                rows.Add(new LixingerUsIndexTrackingFund
                {
                    IndexCode = indexCode,
                    StockCode = fundCode,
                    Name = LixingerUsIndexSyncJob.Str(e, "name"),
                    ShortName = LixingerUsIndexSyncJob.Str(e, "shortName"),
                    AreaCode = LixingerUsIndexSyncJob.Str(e, "areaCode"),
                    Market = LixingerUsIndexSyncJob.Str(e, "market"),
                    Exchange = LixingerUsIndexSyncJob.Str(e, "exchange"),
                    ExchangeType = LixingerUsIndexSyncJob.Str(e, "exchangeType"),
                    AssetScale = Num(e, "assetScale"),
                    SyncedAtUtc = syncedAt
                });
                count++;
            }
            await ctx.InfoAsync($"指数 {indexCode}：拉取 {count} 只跟踪基金。");
        }

        await ctx.InfoAsync($"拉取完成：共 {rows.Count} 行（可能含跨指数重复基金，将按复合主键去重）。");
        if (rows.Count == 0)
        {
            await ctx.WarnAsync("接口返回 0 行，本次不写入数据库。");
            return 0;
        }

        var (inserted, updated) = await TushareSyncHelpers.UpsertAsync(
            ctx.Db,
            ctx.Db.LixingerUsIndexTrackingFunds,
            rows,
            r => TushareSyncHelpers.Key(r.IndexCode, r.StockCode),
            e => TushareSyncHelpers.Key(e.IndexCode, e.StockCode),
            r => r,
            Apply,
            ct);

        await ctx.InfoAsync($"同步完成：新增 {inserted} 行，更新 {updated} 行。");
        return inserted + updated;
    }

    private static void Apply(LixingerUsIndexTrackingFund target, LixingerUsIndexTrackingFund src)
    {
        target.Name = src.Name;
        target.ShortName = src.ShortName;
        target.AreaCode = src.AreaCode;
        target.Market = src.Market;
        target.Exchange = src.Exchange;
        target.ExchangeType = src.ExchangeType;
        target.AssetScale = src.AssetScale;
        target.SyncedAtUtc = src.SyncedAtUtc;
    }

    internal static double? Num(JsonElement e, string name)
        => e.TryGetProperty(name, out var v) && v.ValueKind == JsonValueKind.Number && v.TryGetDouble(out var d)
            ? d
            : null;
}
