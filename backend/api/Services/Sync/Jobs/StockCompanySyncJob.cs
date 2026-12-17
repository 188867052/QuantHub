using Microsoft.EntityFrameworkCore;
using QuantFold.Api.Models;

namespace QuantFold.Api.Services.Sync.Jobs;

/// <summary>
/// 同步 Tushare <c>stock_company</c>（doc_id=112，上市公司基本信息）。
/// 单次约 4500 行上限，按交易所（SSE/SZSE/BSE）分批拉取，按 TsCode 幂等 upsert。
/// </summary>
public sealed class StockCompanySyncJob : ISyncJob
{
    private static readonly string[] Exchanges = { "SSE", "SZSE", "BSE" };

    public string JobKey => "tushare.stock_company";
    public string ApiName => "stock_company";
    public string DisplayName => "上市公司基本信息（Tushare stock_company）";

    private readonly TushareClient _client;
    public StockCompanySyncJob(TushareClient client) => _client = client;

    public async Task<int> ExecuteAsync(SyncRunContext ctx, CancellationToken ct)
    {
        await ctx.InfoAsync("开始调用 Tushare stock_company 接口（按交易所分批）...");
        var connection = await ctx.Variables.GetTushareConnectionAsync(ct);
        await ctx.InfoAsync($"接口地址：{connection.BaseUrl}，单页上限：{connection.PageLimit}，超时：{connection.TimeoutSeconds}s。");

        var syncedAt = DateTime.UtcNow;
        var rows = new List<StockCompany>();

        foreach (var exchange in Exchanges)
        {
            var result = await _client.QueryAllAsync(ApiName, new Dictionary<string, object?>
            {
                ["exchange"] = exchange
            }, connection, ct);

            if (result.Items.Count >= connection.PageLimit)
                await ctx.WarnAsync($"{exchange} 返回 {result.Items.Count} 行，已达单页上限，数据可能被截断。");

            var idx = TushareClient.IndexFields(result.Fields);
            var before = rows.Count;
            foreach (var item in result.Items)
            {
                var tsCode = TushareClient.GetCell(item, idx, "ts_code");
                if (string.IsNullOrWhiteSpace(tsCode)) continue;

                rows.Add(new StockCompany
                {
                    TsCode = tsCode,
                    ComName = TushareClient.GetCell(item, idx, "com_name"),
                    ComId = TushareClient.GetCell(item, idx, "com_id"),
                    Exchange = TushareClient.GetCell(item, idx, "exchange") ?? exchange,
                    Chairman = TushareClient.GetCell(item, idx, "chairman"),
                    Manager = TushareClient.GetCell(item, idx, "manager"),
                    Secretary = TushareClient.GetCell(item, idx, "secretary"),
                    RegCapital = TushareSyncHelpers.ParseDouble(TushareClient.GetCell(item, idx, "reg_capital")),
                    SetupDate = TushareClient.GetCell(item, idx, "setup_date"),
                    Province = TushareClient.GetCell(item, idx, "province"),
                    City = TushareClient.GetCell(item, idx, "city"),
                    Introduction = TushareClient.GetCell(item, idx, "introduction"),
                    Website = TushareClient.GetCell(item, idx, "website"),
                    Email = TushareClient.GetCell(item, idx, "email"),
                    Office = TushareClient.GetCell(item, idx, "office"),
                    Employees = TushareSyncHelpers.ParseInt(TushareClient.GetCell(item, idx, "employees")),
                    MainBusiness = TushareClient.GetCell(item, idx, "main_business"),
                    BusinessScope = TushareClient.GetCell(item, idx, "business_scope"),
                    SyncedAtUtc = syncedAt
                });
            }

            await ctx.InfoAsync($"{exchange}：拉取 {rows.Count - before} 行。");
        }

        await ctx.InfoAsync($"拉取完成：共 {rows.Count} 行。");
        if (rows.Count == 0)
        {
            await ctx.WarnAsync("接口返回 0 行，本次不写入数据库。");
            return 0;
        }

        await ctx.InfoAsync($"开始写入：本地现存 {await ctx.Db.StockCompanies.CountAsync(ct)} 行（upsert）...");

        var (inserted, updated) = await TushareSyncHelpers.UpsertAsync(
            ctx.Db,
            ctx.Db.StockCompanies,
            rows,
            r => TushareSyncHelpers.Key(r.TsCode),
            e => TushareSyncHelpers.Key(e.TsCode),
            r => r,
            Apply,
            ct);

        await ctx.InfoAsync($"同步完成：新增 {inserted} 行，更新 {updated} 行。");
        return inserted + updated;
    }

    private static void Apply(StockCompany target, StockCompany src)
    {
        target.ComName = src.ComName;
        target.ComId = src.ComId;
        target.Exchange = src.Exchange;
        target.Chairman = src.Chairman;
        target.Manager = src.Manager;
        target.Secretary = src.Secretary;
        target.RegCapital = src.RegCapital;
        target.SetupDate = src.SetupDate;
        target.Province = src.Province;
        target.City = src.City;
        target.Introduction = src.Introduction;
        target.Website = src.Website;
        target.Email = src.Email;
        target.Office = src.Office;
        target.Employees = src.Employees;
        target.MainBusiness = src.MainBusiness;
        target.BusinessScope = src.BusinessScope;
        target.SyncedAtUtc = src.SyncedAtUtc;
    }
}
