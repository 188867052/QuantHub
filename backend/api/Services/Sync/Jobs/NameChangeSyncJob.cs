using Microsoft.EntityFrameworkCore;
using QuantFold.Api.Models;

namespace QuantFold.Api.Services.Sync.Jobs;

/// <summary>
/// 同步 Tushare <c>namechange</c>（doc_id=100，股票曾用名）。
/// 接口没有分页保障，按公告年份分片（1990 年至今）拉取，按 (TsCode, StartDate, Name) 幂等 upsert。
/// </summary>
public sealed class NameChangeSyncJob : ISyncJob
{
    private const int StartYear = 1990;

    public string JobKey => "tushare.namechange";
    public string ApiName => "namechange";
    public string DisplayName => "股票曾用名（Tushare namechange）";

    private readonly TushareClient _client;
    public NameChangeSyncJob(TushareClient client) => _client = client;

    public async Task<int> ExecuteAsync(SyncRunContext ctx, CancellationToken ct)
    {
        await ctx.InfoAsync("开始调用 Tushare namechange 接口（按公告年份分片）...");
        var connection = await ctx.Variables.GetTushareConnectionAsync(ct);
        await ctx.InfoAsync($"接口地址：{connection.BaseUrl}，单页上限：{connection.PageLimit}，超时：{connection.TimeoutSeconds}s。");

        var syncedAt = DateTime.UtcNow;
        var rows = new List<NameChange>();
        var ranges = TushareSyncHelpers.YearRanges(StartYear, DateTime.UtcNow.Year).ToList();

        foreach (var (start, end) in ranges)
        {
            var result = await _client.QueryAllAsync(ApiName, new Dictionary<string, object?>
            {
                ["start_date"] = start,
                ["end_date"] = end
            }, connection, ct);

            if (result.Items.Count >= connection.PageLimit)
                await ctx.WarnAsync($"{start[..4]} 年返回 {result.Items.Count} 行，已达单页上限，数据可能被截断。");

            var idx = TushareClient.IndexFields(result.Fields);
            foreach (var item in result.Items)
            {
                var tsCode = TushareClient.GetCell(item, idx, "ts_code");
                var startDate = TushareClient.GetCell(item, idx, "start_date");
                var name = TushareClient.GetCell(item, idx, "name");
                if (string.IsNullOrWhiteSpace(tsCode) || string.IsNullOrWhiteSpace(startDate) || string.IsNullOrWhiteSpace(name))
                    continue;

                rows.Add(new NameChange
                {
                    TsCode = tsCode,
                    StartDate = startDate,
                    Name = name,
                    EndDate = TushareClient.GetCell(item, idx, "end_date"),
                    AnnDate = TushareClient.GetCell(item, idx, "ann_date"),
                    ChangeReason = TushareClient.GetCell(item, idx, "change_reason"),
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

        await ctx.InfoAsync($"开始写入：本地现存 {await ctx.Db.NameChanges.CountAsync(ct)} 行（upsert）...");

        var (inserted, updated) = await TushareSyncHelpers.UpsertAsync(
            ctx.Db,
            ctx.Db.NameChanges,
            rows,
            r => TushareSyncHelpers.Key(r.TsCode, r.StartDate, r.Name),
            e => TushareSyncHelpers.Key(e.TsCode, e.StartDate, e.Name),
            r => r,
            Apply,
            ct);

        await ctx.InfoAsync($"同步完成：新增 {inserted} 行，更新 {updated} 行。");
        return inserted + updated;
    }

    private static void Apply(NameChange target, NameChange src)
    {
        target.EndDate = src.EndDate;
        target.AnnDate = src.AnnDate;
        target.ChangeReason = src.ChangeReason;
        target.SyncedAtUtc = src.SyncedAtUtc;
    }
}
