using Microsoft.EntityFrameworkCore;
using QuantFold.Api.Models;

namespace QuantFold.Api.Services.Sync.Jobs;

/// <summary>
/// 同步 Tushare <c>bse_mapping</c>（doc_id=375，北交所新旧代码对照表）。
/// 数据量很小（不足 300 行），一次全量拉取即可，按 (OCode, NCode) 幂等 upsert。
/// </summary>
public sealed class BseMappingSyncJob : ISyncJob
{
    public string JobKey => "tushare.bse_mapping";
    public string ApiName => "bse_mapping";
    public string DisplayName => "北交所新旧代码对照（Tushare bse_mapping）";

    private readonly TushareClient _client;
    public BseMappingSyncJob(TushareClient client) => _client = client;

    public async Task<int> ExecuteAsync(SyncRunContext ctx, CancellationToken ct)
    {
        await ctx.InfoAsync("开始调用 Tushare bse_mapping 接口（全量）...");
        var connection = await ctx.Variables.GetTushareConnectionAsync(ct);
        await ctx.InfoAsync($"接口地址：{connection.BaseUrl}，单页上限：{connection.PageLimit}，超时：{connection.TimeoutSeconds}s。");

        var result = await _client.QueryAllAsync(ApiName, new Dictionary<string, object?>(), connection, ct);
        await ctx.InfoAsync($"拉取完成：共 {result.Items.Count} 行。");

        var syncedAt = DateTime.UtcNow;
        var idx = TushareClient.IndexFields(result.Fields);
        var rows = new List<BseMapping>(result.Items.Count);
        foreach (var item in result.Items)
        {
            var oCode = TushareClient.GetCell(item, idx, "o_code");
            var nCode = TushareClient.GetCell(item, idx, "n_code");
            if (string.IsNullOrWhiteSpace(oCode) || string.IsNullOrWhiteSpace(nCode)) continue;

            rows.Add(new BseMapping
            {
                OCode = oCode,
                NCode = nCode,
                Name = TushareClient.GetCell(item, idx, "name"),
                ListDate = TushareClient.GetCell(item, idx, "list_date"),
                SyncedAtUtc = syncedAt
            });
        }

        if (rows.Count == 0)
        {
            await ctx.WarnAsync("接口返回 0 行，本次不写入数据库。");
            return 0;
        }

        await ctx.InfoAsync($"开始写入：本地现存 {await ctx.Db.BseMappings.CountAsync(ct)} 行（upsert）...");

        var (inserted, updated) = await TushareSyncHelpers.UpsertAsync(
            ctx.Db,
            ctx.Db.BseMappings,
            rows,
            r => TushareSyncHelpers.Key(r.OCode, r.NCode),
            e => TushareSyncHelpers.Key(e.OCode, e.NCode),
            r => r,
            Apply,
            ct);

        await ctx.InfoAsync($"同步完成：新增 {inserted} 行，更新 {updated} 行。");
        return inserted + updated;
    }

    private static void Apply(BseMapping target, BseMapping src)
    {
        target.Name = src.Name;
        target.ListDate = src.ListDate;
        target.SyncedAtUtc = src.SyncedAtUtc;
    }
}
