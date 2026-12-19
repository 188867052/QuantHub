using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using QuantFold.Api.Models;

namespace QuantFold.Api.Services.Sync.Jobs;

/// <summary>
/// 同步理杏仁「美股指数基础信息」(us/index)。
/// 全量拉取，按 stockCode 幂等 upsert；只插入/更新，不删除本地存量。
/// </summary>
public sealed class LixingerUsIndexSyncJob : ISyncJob
{
    public string JobKey => "lixinger.us_index";
    public string ApiName => "us/index（理杏仁）";
    public string DisplayName => "美股指数基础信息（理杏仁 us/index）";

    private readonly LixingerClient _client;
    public LixingerUsIndexSyncJob(LixingerClient client) => _client = client;

    public async Task<int> ExecuteAsync(SyncRunContext ctx, CancellationToken ct)
    {
        await ctx.InfoAsync("开始同步理杏仁 us/index（美股指数基础信息）...");
        var connection = await ctx.Variables.GetLixingerConnectionAsync(ct);

        var (_, rawRows) = await _client.QueryAsync(
            connection, "us/index", new Dictionary<string, object?> { ["pageIndex"] = 0 }, ct);

        var syncedAt = DateTime.UtcNow;
        var rows = new List<LixingerUsIndex>();
        foreach (var e in rawRows)
        {
            var code = Str(e, "stockCode");
            if (string.IsNullOrWhiteSpace(code)) continue;
            rows.Add(new LixingerUsIndex
            {
                StockCode = code,
                Name = Str(e, "name"),
                AreaCode = Str(e, "areaCode"),
                Market = Str(e, "market"),
                Currency = Str(e, "currency"),
                FsTableType = Str(e, "fsTableType"),
                Source = Str(e, "source"),
                LaunchDate = Str(e, "launchDate"),
                CalculationMethod = Str(e, "calculationMethod"),
                SyncedAtUtc = syncedAt
            });
        }

        await ctx.InfoAsync($"拉取完成：{rows.Count} 行。");
        if (rows.Count == 0)
        {
            await ctx.WarnAsync("接口返回 0 行，本次不写入数据库。");
            return 0;
        }

        var (inserted, updated) = await TushareSyncHelpers.UpsertAsync(
            ctx.Db,
            ctx.Db.LixingerUsIndexes,
            rows,
            r => TushareSyncHelpers.Key(r.StockCode),
            e => TushareSyncHelpers.Key(e.StockCode),
            r => r,
            Apply,
            ct);

        await ctx.InfoAsync($"同步完成：新增 {inserted} 行，更新 {updated} 行。");
        return inserted + updated;
    }

    private static void Apply(LixingerUsIndex target, LixingerUsIndex src)
    {
        target.Name = src.Name;
        target.AreaCode = src.AreaCode;
        target.Market = src.Market;
        target.Currency = src.Currency;
        target.FsTableType = src.FsTableType;
        target.Source = src.Source;
        target.LaunchDate = src.LaunchDate;
        target.CalculationMethod = src.CalculationMethod;
        target.SyncedAtUtc = src.SyncedAtUtc;
    }

    internal static string? Str(JsonElement e, string name)
        => e.TryGetProperty(name, out var v) && v.ValueKind == JsonValueKind.String ? v.GetString() : null;
}
