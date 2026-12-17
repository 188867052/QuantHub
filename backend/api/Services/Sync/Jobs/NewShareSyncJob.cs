using Microsoft.EntityFrameworkCore;
using QuantFold.Api.Models;

namespace QuantFold.Api.Services.Sync.Jobs;

/// <summary>
/// 同步 Tushare <c>new_share</c>（doc_id=123，IPO 新股上市）。
/// 接口单次上限 2000 行且无分页保障，按上网发行年份分片（1990 年至今）拉取，
/// 结果按 TsCode 幂等 upsert。
/// </summary>
public sealed class NewShareSyncJob : ISyncJob
{
    private const int StartYear = 1990;
    private const int ApiRowCap = 2000;

    public string JobKey => "tushare.new_share";
    public string ApiName => "new_share";
    public string DisplayName => "IPO 新股上市（Tushare new_share）";

    private readonly TushareClient _client;
    public NewShareSyncJob(TushareClient client) => _client = client;

    public async Task<int> ExecuteAsync(SyncRunContext ctx, CancellationToken ct)
    {
        await ctx.InfoAsync("开始调用 Tushare new_share 接口（按发行年份分片）...");
        var connection = await ctx.Variables.GetTushareConnectionAsync(ct);
        await ctx.InfoAsync($"接口地址：{connection.BaseUrl}，单页上限：{connection.PageLimit}，超时：{connection.TimeoutSeconds}s。");

        var syncedAt = DateTime.UtcNow;
        var rows = new List<NewShare>();
        var ranges = TushareSyncHelpers.YearRanges(StartYear, DateTime.UtcNow.Year + 1).ToList();

        foreach (var (start, end) in ranges)
        {
            var result = await _client.QueryAllAsync(ApiName, new Dictionary<string, object?>
            {
                ["start_date"] = start,
                ["end_date"] = end
            }, connection, ct);

            if (result.Items.Count >= ApiRowCap)
                await ctx.WarnAsync($"{start[..4]} 年返回 {result.Items.Count} 行，已达接口单次上限，数据可能被截断。");

            var idx = TushareClient.IndexFields(result.Fields);
            foreach (var item in result.Items)
            {
                var tsCode = TushareClient.GetCell(item, idx, "ts_code");
                if (string.IsNullOrWhiteSpace(tsCode)) continue;

                rows.Add(new NewShare
                {
                    TsCode = tsCode,
                    SubCode = TushareClient.GetCell(item, idx, "sub_code"),
                    Name = TushareClient.GetCell(item, idx, "name"),
                    IpoDate = TushareClient.GetCell(item, idx, "ipo_date"),
                    IssueDate = TushareClient.GetCell(item, idx, "issue_date"),
                    Amount = TushareSyncHelpers.ParseDouble(TushareClient.GetCell(item, idx, "amount")),
                    MarketAmount = TushareSyncHelpers.ParseDouble(TushareClient.GetCell(item, idx, "market_amount")),
                    Price = TushareSyncHelpers.ParseDouble(TushareClient.GetCell(item, idx, "price")),
                    Pe = TushareSyncHelpers.ParseDouble(TushareClient.GetCell(item, idx, "pe")),
                    LimitAmount = TushareSyncHelpers.ParseDouble(TushareClient.GetCell(item, idx, "limit_amount")),
                    Funds = TushareSyncHelpers.ParseDouble(TushareClient.GetCell(item, idx, "funds")),
                    Ballot = TushareSyncHelpers.ParseDouble(TushareClient.GetCell(item, idx, "ballot")),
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

        await ctx.InfoAsync($"开始写入：本地现存 {await ctx.Db.NewShares.CountAsync(ct)} 行（upsert）...");

        var (inserted, updated) = await TushareSyncHelpers.UpsertAsync(
            ctx.Db,
            ctx.Db.NewShares,
            rows,
            r => TushareSyncHelpers.Key(r.TsCode),
            e => TushareSyncHelpers.Key(e.TsCode),
            r => r,
            Apply,
            ct);

        await ctx.InfoAsync($"同步完成：新增 {inserted} 行，更新 {updated} 行。");
        return inserted + updated;
    }

    private static void Apply(NewShare target, NewShare src)
    {
        target.SubCode = src.SubCode;
        target.Name = src.Name;
        target.IpoDate = src.IpoDate;
        target.IssueDate = src.IssueDate;
        target.Amount = src.Amount;
        target.MarketAmount = src.MarketAmount;
        target.Price = src.Price;
        target.Pe = src.Pe;
        target.LimitAmount = src.LimitAmount;
        target.Funds = src.Funds;
        target.Ballot = src.Ballot;
        target.SyncedAtUtc = src.SyncedAtUtc;
    }
}
