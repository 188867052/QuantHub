using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using QuantFold.Api.Data;
using QuantFold.Api.Security;
using QuantFold.Api.Services.Sync;

namespace QuantFold.Api.Controllers;

/// <summary>
/// 数据监控：概览「基础数据」各数据集的规模、最新数据日期与同步状态，
/// 并提供股票基础信息的结构分布明细。与「数据同步」共用 sync.manage 权限。
/// </summary>
[ApiController]
[Route("api/admin/data-monitor")]
[RequirePermission("sync.manage")]
public sealed class AdminDataMonitorController : ControllerBase
{
    private const string StockBasicJobKey = "tushare.stock_basic";

    private readonly AppDbContext _db;

    public AdminDataMonitorController(AppDbContext db) => _db = db;

    /// <summary>全部基础数据集的条数、最新数据日期与最近同步状态。</summary>
    [HttpGet("datasets")]
    public async Task<ActionResult<IReadOnlyList<DatasetMonitorDto>>> GetDatasets(CancellationToken ct = default)
        => Ok(await BuildSummariesAsync(ct));

    /// <summary>单个数据集的监控详情：规模、时点、分布与最近运行记录。</summary>
    [HttpGet("datasets/{key}")]
    public async Task<ActionResult<DatasetDetailDto>> GetDataset(string key, CancellationToken ct = default)
    {
        var summaries = await BuildSummariesAsync(ct);
        var meta = summaries.FirstOrDefault(d => string.Equals(d.Key, key, StringComparison.OrdinalIgnoreCase));
        if (meta is null)
            return NotFound(new { message = $"未知的数据集：{key}" });

        var sections = await BuildSectionsAsync(meta.Key, ct);
        var runs = await RecentRunsAsync(meta.JobKey, 10, ct);

        return Ok(new DatasetDetailDto(
            meta.Key, meta.DisplayName, meta.TableName, meta.JobKey,
            meta.TotalCount, meta.LatestDate, meta.LatestDateLabel, meta.LastSyncedAtUtc,
            meta.LastRunAtUtc, meta.LastStatus, meta.LastRowsAffected, meta.IsEnabled,
            sections, runs, TushareDatasetCatalog.Get(meta.Key)));
    }

    private async Task<IReadOnlyList<DatasetMonitorDto>> BuildSummariesAsync(CancellationToken ct)
    {
        var jobs = await _db.SyncJobs.AsNoTracking().ToDictionaryAsync(j => j.JobKey, ct);

        var datasets = new List<DatasetMonitorDto>
        {
            Describe("stock_basic", "股票列表", "StockBasics", "tushare.stock_basic", "最新上市日期",
                await _db.StockBasics.CountAsync(ct),
                await _db.StockBasics.MaxAsync(x => x.ListDate),
                await _db.StockBasics.MaxAsync(x => (DateTime?)x.SyncedAtUtc), jobs),

            Describe("stk_premarket", "每日股本·盘前", "StockPremarkets", "tushare.stk_premarket", "最新交易日期",
                await _db.StockPremarkets.CountAsync(ct),
                await _db.StockPremarkets.MaxAsync(x => x.TradeDate),
                await _db.StockPremarkets.MaxAsync(x => (DateTime?)x.SyncedAtUtc), jobs),

            Describe("trade_cal", "交易日历", "TradeCals", "tushare.trade_cal", "最新日历日期",
                await _db.TradeCals.CountAsync(ct),
                await _db.TradeCals.MaxAsync(x => x.CalDate),
                await _db.TradeCals.MaxAsync(x => (DateTime?)x.SyncedAtUtc), jobs),

            Describe("stock_st", "ST 股票列表", "StockSts", "tushare.stock_st", "最新交易日期",
                await _db.StockSts.CountAsync(ct),
                await _db.StockSts.MaxAsync(x => x.TradeDate),
                await _db.StockSts.MaxAsync(x => (DateTime?)x.SyncedAtUtc), jobs),

            Describe("st", "ST 风险警示板股票", "StRiskStocks", "tushare.st", "最新公告日期",
                await _db.StRiskStocks.CountAsync(ct),
                await _db.StRiskStocks.MaxAsync(x => x.PubDate),
                await _db.StRiskStocks.MaxAsync(x => (DateTime?)x.SyncedAtUtc), jobs),

            Describe("stock_hsgt", "沪深港通股票列表", "HsgtStocks", "tushare.stock_hsgt", "最新交易日期",
                await _db.HsgtStocks.CountAsync(ct),
                await _db.HsgtStocks.MaxAsync(x => x.TradeDate),
                await _db.HsgtStocks.MaxAsync(x => (DateTime?)x.SyncedAtUtc), jobs),

            Describe("namechange", "股票曾用名", "NameChanges", "tushare.namechange", "最新起始日期",
                await _db.NameChanges.CountAsync(ct),
                await _db.NameChanges.MaxAsync(x => x.StartDate),
                await _db.NameChanges.MaxAsync(x => (DateTime?)x.SyncedAtUtc), jobs),

            Describe("stock_company", "上市公司基本信息", "StockCompanies", "tushare.stock_company", "—",
                await _db.StockCompanies.CountAsync(ct),
                null,
                await _db.StockCompanies.MaxAsync(x => (DateTime?)x.SyncedAtUtc), jobs),

            Describe("stk_managers", "上市公司管理层", "StockManagers", "tushare.stk_managers", "最新公告日期",
                await _db.StockManagers.CountAsync(ct),
                await _db.StockManagers.MaxAsync(x => x.AnnDate),
                await _db.StockManagers.MaxAsync(x => (DateTime?)x.SyncedAtUtc), jobs),

            Describe("stk_rewards", "管理层薪酬和持股", "StockRewards", "tushare.stk_rewards", "最新报告期",
                await _db.StockRewards.CountAsync(ct),
                await _db.StockRewards.MaxAsync(x => x.EndDate),
                await _db.StockRewards.MaxAsync(x => (DateTime?)x.SyncedAtUtc), jobs),

            Describe("bse_mapping", "北交所新旧代码对照", "BseMappings", "tushare.bse_mapping", "最新上市日期",
                await _db.BseMappings.CountAsync(ct),
                await _db.BseMappings.MaxAsync(x => x.ListDate),
                await _db.BseMappings.MaxAsync(x => (DateTime?)x.SyncedAtUtc), jobs),

            Describe("new_share", "IPO 新股上市", "NewShares", "tushare.new_share", "最新发行日期",
                await _db.NewShares.CountAsync(ct),
                await _db.NewShares.MaxAsync(x => x.IpoDate),
                await _db.NewShares.MaxAsync(x => (DateTime?)x.SyncedAtUtc), jobs),

            Describe("bak_basic", "股票历史列表", "BakBasics", "tushare.bak_basic", "最新交易日期",
                await _db.BakBasics.CountAsync(ct),
                await _db.BakBasics.MaxAsync(x => x.TradeDate),
                await _db.BakBasics.MaxAsync(x => (DateTime?)x.SyncedAtUtc), jobs),

            Describe("daily", "A股日线行情", "DailyQuotes", "tushare.daily", "最新交易日期",
                await _db.DailyQuotes.CountAsync(ct),
                await _db.DailyQuotes.MaxAsync(x => x.TradeDate),
                await _db.DailyQuotes.MaxAsync(x => (DateTime?)x.SyncedAtUtc), jobs)
        };

        return datasets;
    }

    private async Task<IReadOnlyList<MonitorSectionDto>> BuildSectionsAsync(string key, CancellationToken ct)
    {
        var sections = new List<MonitorSectionDto>();
        switch (key)
        {
            case "stock_basic":
                sections.Add(new MonitorSectionDto("上市状态", await TopAsync(_db.StockBasics, x => x.ListStatus, 10, ct)));
                sections.Add(new MonitorSectionDto("市场板块", await TopAsync(_db.StockBasics, x => x.Market, 10, ct)));
                sections.Add(new MonitorSectionDto("交易所", await TopAsync(_db.StockBasics, x => x.Exchange, 10, ct)));
                sections.Add(new MonitorSectionDto("沪深港通", await TopAsync(_db.StockBasics, x => x.IsHs, 10, ct)));
                sections.Add(new MonitorSectionDto("行业 Top 10", await TopAsync(_db.StockBasics, x => x.Industry, 10, ct)));
                sections.Add(new MonitorSectionDto("地区 Top 10", await TopAsync(_db.StockBasics, x => x.Area, 10, ct)));
                break;

            case "stk_premarket":
                sections.Add(new MonitorSectionDto("最近交易日条数", await RecentSeriesAsync(_db.StockPremarkets, x => x.TradeDate, 10, ct)));
                break;

            case "trade_cal":
                sections.Add(new MonitorSectionDto("交易所", await TopAsync(_db.TradeCals, x => x.Exchange, 10, ct)));
                sections.Add(new MonitorSectionDto("是否交易日（1 交易 / 0 休市）", await TopAsync(_db.TradeCals, x => x.IsOpen, 10, ct)));
                break;

            case "stock_st":
                sections.Add(new MonitorSectionDto("ST 类型", await TopAsync(_db.StockSts, x => x.TypeName, 10, ct)));
                sections.Add(new MonitorSectionDto("最近交易日条数", await RecentSeriesAsync(_db.StockSts, x => x.TradeDate, 10, ct)));
                break;

            case "st":
                sections.Add(new MonitorSectionDto("变更类型 Top 10", await TopAsync(_db.StRiskStocks, x => x.StType, 10, ct)));
                sections.Add(new MonitorSectionDto("最近公告日期条数", await RecentSeriesAsync(_db.StRiskStocks, x => x.PubDate, 10, ct)));
                break;

            case "stock_hsgt":
                sections.Add(new MonitorSectionDto("通道类型", await TopAsync(_db.HsgtStocks, x => x.TypeName, 10, ct)));
                sections.Add(new MonitorSectionDto("最近交易日条数", await RecentSeriesAsync(_db.HsgtStocks, x => x.TradeDate, 10, ct)));
                break;

            case "namechange":
                sections.Add(new MonitorSectionDto("变更原因 Top 10", await TopAsync(_db.NameChanges, x => x.ChangeReason, 10, ct)));
                sections.Add(new MonitorSectionDto("最近起始日期条数", await RecentSeriesAsync(_db.NameChanges, x => x.StartDate, 10, ct)));
                break;

            case "stock_company":
                sections.Add(new MonitorSectionDto("交易所", await TopAsync(_db.StockCompanies, x => x.Exchange, 10, ct)));
                sections.Add(new MonitorSectionDto("省份 Top 10", await TopAsync(_db.StockCompanies, x => x.Province, 10, ct)));
                sections.Add(new MonitorSectionDto("城市 Top 10", await TopAsync(_db.StockCompanies, x => x.City, 10, ct)));
                break;

            case "stk_managers":
                sections.Add(new MonitorSectionDto("岗位类别 Top 10", await TopAsync(_db.StockManagers, x => x.Lev, 10, ct)));
                sections.Add(new MonitorSectionDto("性别", await TopAsync(_db.StockManagers, x => x.Gender, 10, ct)));
                sections.Add(new MonitorSectionDto("最近公告日期条数", await RecentSeriesAsync(_db.StockManagers, x => x.AnnDate, 10, ct)));
                break;

            case "stk_rewards":
                sections.Add(new MonitorSectionDto("报告期条数", await RecentSeriesAsync(_db.StockRewards, x => x.EndDate, 10, ct)));
                break;

            case "bse_mapping":
                sections.Add(new MonitorSectionDto("按上市日期 Top 10", await TopAsync(_db.BseMappings, x => x.ListDate, 10, ct)));
                break;

            case "new_share":
                sections.Add(new MonitorSectionDto("最近发行日期条数", await RecentSeriesAsync(_db.NewShares, x => x.IpoDate, 10, ct)));
                break;

            case "bak_basic":
                sections.Add(new MonitorSectionDto("行业 Top 10", await TopAsync(_db.BakBasics, x => x.Industry, 10, ct)));
                sections.Add(new MonitorSectionDto("地区 Top 10", await TopAsync(_db.BakBasics, x => x.Area, 10, ct)));
                sections.Add(new MonitorSectionDto("最近交易日条数", await RecentSeriesAsync(_db.BakBasics, x => x.TradeDate, 10, ct)));
                break;

            case "daily":
                sections.Add(new MonitorSectionDto("最近交易日条数", await RecentSeriesAsync(_db.DailyQuotes, x => x.TradeDate, 10, ct)));
                break;

            default:
                return Array.Empty<MonitorSectionDto>();
        }

        return sections;
    }

    /// <summary>按字段分组并按条数取 Top N。</summary>
    private static async Task<IReadOnlyList<DistributionItem>> TopAsync<T>(
        IQueryable<T> query,
        System.Linq.Expressions.Expression<Func<T, string?>> selector,
        int take,
        CancellationToken ct) where T : class
    {
        var rows = await query
            .GroupBy(selector)
            .Select(g => new { Key = g.Key, Count = g.Count() })
            .OrderByDescending(x => x.Count)
            .Take(take)
            .ToListAsync(ct);

        return rows
            .Select(x => new DistributionItem(string.IsNullOrWhiteSpace(x.Key) ? "未标注" : x.Key!, x.Count))
            .ToList();
    }

    /// <summary>按日期字段分组，取最近 N 个日期（升序展示）。</summary>
    private static async Task<IReadOnlyList<DistributionItem>> RecentSeriesAsync<T>(
        IQueryable<T> query,
        System.Linq.Expressions.Expression<Func<T, string?>> selector,
        int take,
        CancellationToken ct) where T : class
    {
        var rows = await query
            .GroupBy(selector)
            .Select(g => new { Key = g.Key, Count = g.Count() })
            .OrderByDescending(x => x.Key)
            .Take(take)
            .ToListAsync(ct);

        return rows
            .OrderBy(x => x.Key)
            .Select(x => new DistributionItem(string.IsNullOrWhiteSpace(x.Key) ? "未标注" : x.Key!, x.Count))
            .ToList();
    }

    private async Task<IReadOnlyList<MonitorRunDto>> RecentRunsAsync(string jobKey, int take, CancellationToken ct)
    {
        var runs = await _db.SyncRuns.AsNoTracking()
            .Where(r => r.Job!.JobKey == jobKey)
            .OrderByDescending(r => r.Id)
            .Take(take)
            .Select(r => new
            {
                r.Id,
                r.StartedAtUtc,
                r.FinishedAtUtc,
                r.Status,
                r.RowsAffected,
                r.Attempt,
                r.DurationMs,
                r.ErrorMessage
            })
            .ToListAsync(ct);

        return runs
            .Select(r => new MonitorRunDto(
                r.Id, r.StartedAtUtc, r.FinishedAtUtc, r.Status.ToString(),
                r.RowsAffected, r.Attempt, r.DurationMs, r.ErrorMessage))
            .ToList();
    }

    private static DatasetMonitorDto Describe(
        string key,
        string displayName,
        string tableName,
        string jobKey,
        string latestDateLabel,
        int totalCount,
        string? latestDate,
        DateTime? lastSyncedAtUtc,
        IReadOnlyDictionary<string, Models.SyncJob> jobs)
    {
        jobs.TryGetValue(jobKey, out var job);
        return new DatasetMonitorDto(
            key,
            displayName,
            tableName,
            jobKey,
            totalCount,
            latestDate,
            latestDateLabel,
            lastSyncedAtUtc,
            job?.LastFinishedAtUtc,
            job?.LastStatus,
            job?.LastRowsAffected,
            job?.IsEnabled ?? false);
    }

    [HttpGet("stock-basic")]
    public async Task<ActionResult<StockBasicMonitorDto>> GetStockBasic(CancellationToken ct = default)
    {
        var query = _db.StockBasics.AsNoTracking();
        var total = await query.CountAsync(ct);

        DateTime? lastSyncedAtUtc = null;
        DateTime? firstSyncedAtUtc = null;
        string? latestListDate = null;
        string? earliestListDate = null;

        if (total > 0)
        {
            lastSyncedAtUtc = await query.MaxAsync(x => (DateTime?)x.SyncedAtUtc, ct);
            firstSyncedAtUtc = await query.MinAsync(x => (DateTime?)x.SyncedAtUtc, ct);
            latestListDate = await query.MaxAsync(x => x.ListDate, ct);
            earliestListDate = await query.MinAsync(x => x.ListDate, ct);
        }

        var byMarket = await DistributionAsync(query.GroupBy(x => x.Market), ct);
        var byExchange = await DistributionAsync(query.GroupBy(x => x.Exchange), ct);
        var byListStatus = await DistributionAsync(query.GroupBy(x => x.ListStatus), ct);
        var byIsHs = await DistributionAsync(query.GroupBy(x => x.IsHs), ct);

        var topIndustries = (await query
                .Where(x => x.Industry != null && x.Industry != "")
                .GroupBy(x => x.Industry)
                .Select(g => new { Key = g.Key, Count = g.Count() })
                .ToListAsync(ct))
            .OrderByDescending(x => x.Count)
            .Take(10)
            .Select(x => new DistributionItem(x.Key!, x.Count))
            .ToList();

        var topAreas = (await query
                .Where(x => x.Area != null && x.Area != "")
                .GroupBy(x => x.Area)
                .Select(g => new { Key = g.Key, Count = g.Count() })
                .ToListAsync(ct))
            .OrderByDescending(x => x.Count)
            .Take(10)
            .Select(x => new DistributionItem(x.Key!, x.Count))
            .ToList();

        var runs = await _db.SyncRuns.AsNoTracking()
            .Where(r => r.Job!.JobKey == StockBasicJobKey)
            .OrderByDescending(r => r.Id)
            .Take(5)
            .Select(r => new
            {
                r.Id,
                r.StartedAtUtc,
                r.FinishedAtUtc,
                r.Status,
                r.RowsAffected,
                r.Attempt,
                r.DurationMs,
                r.ErrorMessage
            })
            .ToListAsync(ct);

        var recentRuns = runs
            .Select(r => new MonitorRunDto(
                r.Id, r.StartedAtUtc, r.FinishedAtUtc, r.Status.ToString(),
                r.RowsAffected, r.Attempt, r.DurationMs, r.ErrorMessage))
            .ToList();

        int CountOf(IReadOnlyList<DistributionItem> items, string name)
            => items.FirstOrDefault(x => string.Equals(x.Name, name, StringComparison.OrdinalIgnoreCase))?.Count ?? 0;

        return Ok(new StockBasicMonitorDto(
            total,
            lastSyncedAtUtc,
            firstSyncedAtUtc,
            latestListDate,
            earliestListDate,
            CountOf(byListStatus, "L"),
            CountOf(byListStatus, "D"),
            CountOf(byListStatus, "P"),
            byIsHs.Where(x => x.Name is "H" or "S").Sum(x => x.Count),
            byMarket,
            byExchange,
            byListStatus,
            byIsHs,
            topIndustries,
            topAreas,
            recentRuns));
    }

    private static async Task<IReadOnlyList<DistributionItem>> DistributionAsync(
        IQueryable<IGrouping<string?, Models.StockBasic>> grouped,
        CancellationToken ct)
    {
        var rows = await grouped
            .Select(g => new { Key = g.Key, Count = g.Count() })
            .ToListAsync(ct);

        return rows
            .Select(x => new DistributionItem(
                string.IsNullOrWhiteSpace(x.Key) ? "未标注" : x.Key!,
                x.Count))
            .OrderByDescending(x => x.Count)
            .ToList();
    }
}

public sealed record StockBasicMonitorDto(
    int TotalCount,
    DateTime? LastSyncedAtUtc,
    DateTime? FirstSyncedAtUtc,
    string? LatestListDate,
    string? EarliestListDate,
    int ListedCount,
    int DelistedCount,
    int PausedCount,
    int HsCount,
    IReadOnlyList<DistributionItem> ByMarket,
    IReadOnlyList<DistributionItem> ByExchange,
    IReadOnlyList<DistributionItem> ByListStatus,
    IReadOnlyList<DistributionItem> ByIsHs,
    IReadOnlyList<DistributionItem> TopIndustries,
    IReadOnlyList<DistributionItem> TopAreas,
    IReadOnlyList<MonitorRunDto> RecentRuns);

public sealed record DistributionItem(string Name, int Count);

/// <summary>单个数据集的监控摘要。</summary>
public sealed record DatasetMonitorDto(
    string Key,
    string DisplayName,
    string TableName,
    string JobKey,
    int TotalCount,
    string? LatestDate,
    string LatestDateLabel,
    DateTime? LastSyncedAtUtc,
    DateTime? LastRunAtUtc,
    string? LastStatus,
    int? LastRowsAffected,
    bool IsEnabled);

/// <summary>详情页里的一个分布区块（标题 + 分组统计）。</summary>
public sealed record MonitorSectionDto(string Title, IReadOnlyList<DistributionItem> Items);

/// <summary>单个数据集的监控详情。</summary>
public sealed record DatasetDetailDto(
    string Key,
    string DisplayName,
    string TableName,
    string JobKey,
    int TotalCount,
    string? LatestDate,
    string LatestDateLabel,
    DateTime? LastSyncedAtUtc,
    DateTime? LastRunAtUtc,
    string? LastStatus,
    int? LastRowsAffected,
    bool IsEnabled,
    IReadOnlyList<MonitorSectionDto> Sections,
    IReadOnlyList<MonitorRunDto> RecentRuns,
    TushareApiDoc? Documentation);


public sealed record MonitorRunDto(
    long Id,
    DateTime StartedAtUtc,
    DateTime? FinishedAtUtc,
    string Status,
    int RowsAffected,
    int Attempt,
    long DurationMs,
    string? ErrorMessage);
