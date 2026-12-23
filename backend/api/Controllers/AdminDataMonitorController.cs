using System.Globalization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using QuantHub.Api.Data;
using QuantHub.Api.Security;
using QuantHub.Api.Services.Sync;

namespace QuantHub.Api.Controllers;

/// <summary>
/// 数据监控：概览全部数据集（基础数据集 + Tushare 积分接口独立表）的规模、
/// 最新数据日期与同步状态，并提供股票基础信息的结构分布明细。
/// 与「数据同步」共用 sync.manage 权限。列表使用服务端分页，避免一次构建数百张表。
/// </summary>
[ApiController]
[Route("api/admin/data-monitor")]
[RequirePermission("sync.manage")]
public sealed class AdminDataMonitorController : ControllerBase
{
    private const string StockBasicJobKey = "tushare.stock_basic";
    private const string SectionsCacheKeyPrefix = "dataset.sections.v2.";

    private readonly AppDbContext _db;
    private readonly SqliteTableStatsService _tableStats;
    private readonly IMemoryCache _cache;

    public AdminDataMonitorController(AppDbContext db, SqliteTableStatsService tableStats, IMemoryCache cache)
    {
        _db = db;
        _tableStats = tableStats;
        _cache = cache;
    }

    /// <summary>全部数据集的元信息（内存构建，不查库）。</summary>
    private static IReadOnlyList<DatasetMeta> BuildMetas()
    {
        var metas = new List<DatasetMeta>(230)
        {
            new("stock_basic", "股票列表", "StockBasics", "tushare.stock_basic", "基础数据", "最新上市日期", "ListDate", false),
            new("stk_premarket", "每日股本·盘前", "StockPremarkets", "tushare.stk_premarket", "基础数据", "最新交易日期", "TradeDate", false),
            new("trade_cal", "交易日历", "TradeCals", "tushare.trade_cal", "基础数据", "最新日历日期", "CalDate", false),
            new("stock_st", "ST 股票列表", "StockSts", "tushare.stock_st", "基础数据", "最新交易日期", "TradeDate", false),
            new("st", "ST 风险警示板股票", "StRiskStocks", "tushare.st", "基础数据", "最新公告日期", "PubDate", false),
            new("stock_hsgt", "沪深港通股票列表", "HsgtStocks", "tushare.stock_hsgt", "基础数据", "最新交易日期", "TradeDate", false),
            new("namechange", "股票曾用名", "NameChanges", "tushare.namechange", "基础数据", "最新起始日期", "StartDate", false),
            new("stock_company", "上市公司基本信息", "StockCompanies", "tushare.stock_company", "基础数据", "—", null, false),
            new("stk_managers", "上市公司管理层", "StockManagers", "tushare.stk_managers", "基础数据", "最新公告日期", "AnnDate", false),
            new("stk_rewards", "管理层薪酬和持股", "StockRewards", "tushare.stk_rewards", "基础数据", "最新报告期", "EndDate", false),
            new("bse_mapping", "北交所新旧代码对照", "BseMappings", "tushare.bse_mapping", "基础数据", "最新上市日期", "ListDate", false),
            new("new_share", "IPO 新股上市", "NewShares", "tushare.new_share", "基础数据", "最新发行日期", "IpoDate", false),
            new("bak_basic", "股票历史列表", "BakBasics", "tushare.bak_basic", "基础数据", "最新交易日期", "TradeDate", false),
            new("daily", "A股日线行情", "DailyQuotes", "tushare.daily", "基础数据", "最新交易日期", "TradeDate", false)
        };

        // 209 个 Tushare 积分接口：每张独立表即一个数据集，表名 = key，jobKey = tushare.api_{key}。
        foreach (var spec in TushareApiCatalog.All.Where(s => !s.AlreadyExists))
        {
            metas.Add(new DatasetMeta(
                spec.Key,
                spec.DisplayName,
                TushareApiTableSchema.TableName(spec),
                "tushare.api_" + spec.Key,
                spec.Category,
                spec.DateField is null ? "—" : "最新数据日期",
                TushareApiTableSchema.DataDateColumn,
                true));
        }

        return metas;
    }

    private static readonly IReadOnlyList<DatasetMeta> AllMetas = BuildMetas();

    /// <summary>数据集分页列表：支持搜索、分类筛选、字段排序，页码从 1 开始。</summary>
    [HttpGet("datasets")]
    public async Task<ActionResult<DatasetPageDto>> GetDatasets(
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20,
        [FromQuery] string? search = null,
        [FromQuery] string? category = null,
        [FromQuery] string? sortBy = null,
        [FromQuery] string? sortDir = null,
        CancellationToken ct = default)
    {
        var safePage = Math.Max(1, page);
        var safePageSize = Math.Clamp(pageSize, 1, 200);

        var filtered = FilterMetas(search, category);
        // 一次查询加载全部任务；行数/列数/最早与最新日期/最近同步时间已在启动时与同步成功后
        // 物化到 SyncJobs（见 SqliteTableStatsService），列表页不再逐表查询。
        var jobs = await _db.SyncJobs.AsNoTracking().ToDictionaryAsync(j => j.JobKey, ct);

        var totalRows = filtered.Sum(m =>
            jobs.TryGetValue(m.JobKey, out var job) ? job.RowCount ?? 0L : 0L);
        var totalPages = Math.Max(1, (int)Math.Ceiling(filtered.Count / (double)safePageSize));
        var currentPage = Math.Min(safePage, totalPages);

        // 摘要数量有限（约 220 条）且全部在内存里：先整体排序再分页，保证跨页顺序稳定。
        // 不传 sortBy（或 default）时保留 FilterMetas 的基础数据优先 + 分类 + 名称顺序。
        var all = filtered.Select(meta => Describe(meta, jobs)).ToList();
        var descending = string.Equals(sortDir, "desc", StringComparison.OrdinalIgnoreCase);
        IEnumerable<DatasetMonitorDto> ordered = all;
        if (!string.IsNullOrWhiteSpace(sortBy) &&
            !string.Equals(sortBy, "default", StringComparison.OrdinalIgnoreCase))
        {
            ordered = all.OrderBy(item => SortKey(item, sortBy), new MonitorSortComparer(descending));
        }

        var items = ordered
            .Skip((currentPage - 1) * safePageSize)
            .Take(safePageSize)
            .ToList();

        return Ok(new DatasetPageDto(
            items,
            filtered.Count,
            totalRows,
            currentPage,
            safePageSize,
            totalPages,
            BuildCategories()));
    }

    /// <summary>可排序字段白名单：返回 null 的字段保持原顺序。</summary>
    private static object? SortKey(DatasetMonitorDto item, string field) => field switch
    {
        "name" => item.DisplayName,
        "category" => item.Category,
        "table" => item.TableName,
        "columns" => (long)item.ColumnCount,
        "rows" => (long)item.TotalCount,
        "latest" => item.LatestDate,
        "earliest" => item.EarliestDate,
        "synced" => item.LastSyncedAtUtc,
        "run" => item.LastRunAtUtc,
        "status" => item.LastStatus,
        _ => null
    };

    /// <summary>排序比较器：空值恒排末尾，日期/数值用自身类型比较，字符串忽略大小写。</summary>
    private sealed class MonitorSortComparer(bool descending) : IComparer<object?>
    {
        public int Compare(object? x, object? y)
        {
            if (x is null) return y is null ? 0 : 1;
            if (y is null) return -1;
            var result = x is string sx && y is string sy
                ? StringComparer.OrdinalIgnoreCase.Compare(sx, sy)
                : Comparer<object>.Default.Compare(x, y);
            return descending ? -result : result;
        }
    }

    /// <summary>单个数据集的监控详情：规模、时点、分布与最近运行记录。</summary>
    [HttpGet("datasets/{key}")]
    public async Task<ActionResult<DatasetDetailDto>> GetDataset(string key, CancellationToken ct = default)
    {
        var meta = AllMetas.FirstOrDefault(m => string.Equals(m.Key, key, StringComparison.OrdinalIgnoreCase));
        if (meta is null)
            return NotFound(new { message = $"未知的数据集：{key}" });

        // 行数/列数/新鲜度合并为一次连接读取，避免三次 OpenAsync 往返。
        var stats = await _tableStats.GetTableStatsAsync(meta.TableName, meta.DateColumn, ct);

        var job = await _db.SyncJobs.AsNoTracking().FirstOrDefaultAsync(j => j.JobKey == meta.JobKey, ct);

        // sections 是对整张表做 GROUP BY 的分布统计，大表（stk_managers 57 万行、
        // stk_rewards 118 万行）全表扫描可达 1-2 秒。这些数据只在同步成功后变化，
        // 按「schema 版本 + 物化快照」构造缓存键：DDL 变更或数据刷新后自动失效。
        var sections = await GetSectionsCachedAsync(meta, job, ct);
        var runs = await RecentRunsAsync(meta.JobKey, 10, ct);

        return Ok(new DatasetDetailDto(
            meta.Key, meta.DisplayName, meta.Category, meta.TableName, meta.JobKey,
            (int)stats.RowCount, stats.ColumnCount, stats.Freshness.LatestDate,
            stats.Freshness.EarliestDate, meta.LatestDateLabel, stats.Freshness.SyncedAtUtc,
            job?.LastFinishedAtUtc, job?.LastStatus, job?.LastRowsAffected, job?.IsEnabled ?? false,
            sections, runs, TushareDatasetCatalog.Get(meta.Key)));
    }

    private static IReadOnlyList<DatasetMeta> FilterMetas(string? search, string? category)
    {
        IEnumerable<DatasetMeta> query = AllMetas;
        if (!string.IsNullOrWhiteSpace(category) &&
            !string.Equals(category, "all", StringComparison.OrdinalIgnoreCase))
        {
            query = query.Where(m => string.Equals(m.Category, category, StringComparison.OrdinalIgnoreCase));
        }

        var keyword = search?.Trim();
        if (!string.IsNullOrEmpty(keyword))
        {
            query = query.Where(m =>
                m.Key.Contains(keyword, StringComparison.OrdinalIgnoreCase) ||
                m.DisplayName.Contains(keyword, StringComparison.OrdinalIgnoreCase) ||
                m.TableName.Contains(keyword, StringComparison.OrdinalIgnoreCase) ||
                m.Category.Contains(keyword, StringComparison.OrdinalIgnoreCase));
        }

        // 基础数据集在前，其余按分类 + 名称排序，保证顺序稳定。
        return query
            .OrderBy(m => m.IsJsonTable)
            .ThenBy(m => m.Category, StringComparer.OrdinalIgnoreCase)
            .ThenBy(m => m.DisplayName, StringComparer.OrdinalIgnoreCase)
            .ToList();
    }

    private static IReadOnlyList<DatasetCategoryDto> BuildCategories()
        => AllMetas
            .GroupBy(m => m.Category, StringComparer.OrdinalIgnoreCase)
            .Select(g => new DatasetCategoryDto(g.Key, g.Count()))
            .OrderByDescending(c => c.Count)
            .ThenBy(c => c.Category, StringComparer.OrdinalIgnoreCase)
            .ToList();

    /// <summary>
    /// 带缓存的分布统计。缓存键 = schema 版本 + 同步物化快照（同步时间/行数/最新日期）。
    /// 任一项变化都说明表结构或数据已更新，缓存自动失效；命中时零 GROUP BY 全表扫描。
    /// 运行态字段（如最近运行记录）不入缓存，始终实时查询。
    /// </summary>
    private async Task<IReadOnlyList<MonitorSectionDto>> GetSectionsCachedAsync(
        DatasetMeta meta, Models.SyncJob? job, CancellationToken ct)
    {
        var schemaVersion = await _tableStats.GetSchemaVersionAsync(ct);
        var cacheKey = BuildSectionsCacheKey(schemaVersion, meta.Key, job);

        if (_cache.TryGetValue(cacheKey, out IReadOnlyList<MonitorSectionDto>? cached) && cached is not null)
            return cached;

        var sections = await BuildSectionsAsync(meta, ct);
        _cache.Set(cacheKey, sections, new MemoryCacheEntryOptions
        {
            // 分布数据只在同步后变化，缓存 12 小时足够；带 Size 以符合缓存 SizeLimit=10000。
            Size = 1,
            AbsoluteExpirationRelativeToNow = TimeSpan.FromHours(12)
        });
        return sections;
    }

    /// <summary>构造 sections 缓存键：schema 版本 + 数据集 key + 物化快照。任一变化即失效。</summary>
    internal static string BuildSectionsCacheKey(int schemaVersion, string datasetKey, Models.SyncJob? job)
    {
        var stamp = job is null
            ? "none"
            : string.Join('|',
                job.DataSyncedAtUtc?.ToString("o", CultureInfo.InvariantCulture) ?? "-",
                job.RowCount?.ToString(CultureInfo.InvariantCulture) ?? "-",
                job.LatestDate ?? "-");
        return $"{SectionsCacheKeyPrefix}{schemaVersion}.{datasetKey}.{stamp}";
    }

    private async Task<IReadOnlyList<MonitorSectionDto>> BuildSectionsAsync(DatasetMeta meta, CancellationToken ct)
    {
        // 通用 Tushare 表：用固定列做最近日期条数与股票代码 Top 10。
        if (meta.IsJsonTable)
        {
            var sections = new List<MonitorSectionDto>();
            var dates = await _tableStats.GetGroupCountsAsync(
                meta.TableName, TushareApiTableSchema.DataDateColumn, 10, orderByKey: true, ct);
            if (dates.Count > 0)
                sections.Add(new MonitorSectionDto("最近数据日期条数", ToDistribution(dates)));

            var codes = await _tableStats.GetGroupCountsAsync(
                meta.TableName, TushareApiTableSchema.StockCodeColumn, 10, orderByKey: false, ct);
            if (codes.Count > 0)
                sections.Add(new MonitorSectionDto("股票代码 Top 10", ToDistribution(codes)));
            return sections;
        }

        var result = new List<MonitorSectionDto>();
        switch (meta.Key)
        {
            case "stock_basic":
                result.Add(new MonitorSectionDto("上市状态", await TopAsync(_db.StockBasics, x => x.ListStatus, 10, ct)));
                result.Add(new MonitorSectionDto("市场板块", await TopAsync(_db.StockBasics, x => x.Market, 10, ct)));
                result.Add(new MonitorSectionDto("交易所", await TopAsync(_db.StockBasics, x => x.Exchange, 10, ct)));
                result.Add(new MonitorSectionDto("沪深港通", await TopAsync(_db.StockBasics, x => x.IsHs, 10, ct)));
                result.Add(new MonitorSectionDto("行业 Top 10", await TopAsync(_db.StockBasics, x => x.Industry, 10, ct)));
                result.Add(new MonitorSectionDto("地区 Top 10", await TopAsync(_db.StockBasics, x => x.Area, 10, ct)));
                break;

            case "stk_premarket":
                result.Add(new MonitorSectionDto("最近交易日条数", await RecentSeriesAsync(_db.StockPremarkets, x => x.TradeDate, 10, ct)));
                break;

            case "trade_cal":
                result.Add(new MonitorSectionDto("交易所", await TopAsync(_db.TradeCals, x => x.Exchange, 10, ct)));
                result.Add(new MonitorSectionDto("是否交易日（1 交易 / 0 休市）", await TopAsync(_db.TradeCals, x => x.IsOpen, 10, ct)));
                break;

            case "stock_st":
                result.Add(new MonitorSectionDto("ST 类型", await TopAsync(_db.StockSts, x => x.TypeName, 10, ct)));
                result.Add(new MonitorSectionDto("最近交易日条数", await RecentSeriesAsync(_db.StockSts, x => x.TradeDate, 10, ct)));
                break;

            case "st":
                result.Add(new MonitorSectionDto("变更类型 Top 10", await TopAsync(_db.StRiskStocks, x => x.StType, 10, ct)));
                result.Add(new MonitorSectionDto("最近公告日期条数", await RecentSeriesAsync(_db.StRiskStocks, x => x.PubDate, 10, ct)));
                break;

            case "stock_hsgt":
                result.Add(new MonitorSectionDto("通道类型", await TopAsync(_db.HsgtStocks, x => x.TypeName, 10, ct)));
                result.Add(new MonitorSectionDto("最近交易日条数", await RecentSeriesAsync(_db.HsgtStocks, x => x.TradeDate, 10, ct)));
                break;

            case "namechange":
                result.Add(new MonitorSectionDto("变更原因 Top 10", await TopAsync(_db.NameChanges, x => x.ChangeReason, 10, ct)));
                result.Add(new MonitorSectionDto("最近起始日期条数", await RecentSeriesAsync(_db.NameChanges, x => x.StartDate, 10, ct)));
                break;

            case "stock_company":
                result.Add(new MonitorSectionDto("交易所", await TopAsync(_db.StockCompanies, x => x.Exchange, 10, ct)));
                result.Add(new MonitorSectionDto("省份 Top 10", await TopAsync(_db.StockCompanies, x => x.Province, 10, ct)));
                result.Add(new MonitorSectionDto("城市 Top 10", await TopAsync(_db.StockCompanies, x => x.City, 10, ct)));
                break;

            case "stk_managers":
                result.Add(new MonitorSectionDto("岗位类别 Top 10", await TopAsync(_db.StockManagers, x => x.Lev, 10, ct)));
                result.Add(new MonitorSectionDto("性别", await TopAsync(_db.StockManagers, x => x.Gender, 10, ct)));
                result.Add(new MonitorSectionDto("最近公告日期条数", await RecentSeriesAsync(_db.StockManagers, x => x.AnnDate, 10, ct)));
                break;

            case "stk_rewards":
                result.Add(new MonitorSectionDto("报告期条数", await RecentSeriesAsync(_db.StockRewards, x => x.EndDate, 10, ct)));
                break;

            case "bse_mapping":
                result.Add(new MonitorSectionDto("按上市日期 Top 10", await TopAsync(_db.BseMappings, x => x.ListDate, 10, ct)));
                break;

            case "new_share":
                result.Add(new MonitorSectionDto("最近发行日期条数", await RecentSeriesAsync(_db.NewShares, x => x.IpoDate, 10, ct)));
                break;

            case "bak_basic":
                result.Add(new MonitorSectionDto("行业 Top 10", await TopAsync(_db.BakBasics, x => x.Industry, 10, ct)));
                result.Add(new MonitorSectionDto("地区 Top 10", await TopAsync(_db.BakBasics, x => x.Area, 10, ct)));
                result.Add(new MonitorSectionDto("最近交易日条数", await RecentSeriesAsync(_db.BakBasics, x => x.TradeDate, 10, ct)));
                break;

            case "daily":
                result.Add(new MonitorSectionDto("最近交易日条数", await RecentSeriesAsync(_db.DailyQuotes, x => x.TradeDate, 10, ct)));
                break;
        }

        return result;
    }

    private static IReadOnlyList<DistributionItem> ToDistribution(IReadOnlyList<TableValueCount> rows)
        => rows.Select(x => new DistributionItem(
            string.IsNullOrWhiteSpace(x.Key) ? "未标注" : x.Key, x.Count)).ToList();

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
        DatasetMeta meta,
        IReadOnlyDictionary<string, Models.SyncJob> jobs)
    {
        jobs.TryGetValue(meta.JobKey, out var job);
        return new DatasetMonitorDto(
            meta.Key, meta.DisplayName, meta.Category, meta.TableName, meta.JobKey,
            (int)(job?.RowCount ?? 0), job?.ColumnCount ?? 0, job?.LatestDate, job?.EarliestDate,
            meta.LatestDateLabel, job?.DataSyncedAtUtc, job?.LastFinishedAtUtc,
            job?.LastStatus, job?.LastRowsAffected, job?.IsEnabled ?? false);
    }

    [HttpGet("stock-basic")]
    public async Task<ActionResult<StockBasicMonitorDto>> GetStockBasic(CancellationToken ct = default)
    {
        var query = _db.StockBasics.AsNoTracking();
        var total = (int)await _tableStats.GetRowCountAsync("StockBasics", ct);

        // 4 次 Max/Min 合并为一次 GroupBy(_ => 1) 聚合，减少三次数据库往返。
        var bounds = total > 0
            ? await query
                .GroupBy(_ => 1)
                .Select(g => new
                {
                    LastSynced = g.Max(x => (DateTime?)x.SyncedAtUtc),
                    FirstSynced = g.Min(x => (DateTime?)x.SyncedAtUtc),
                    LatestList = g.Max(x => x.ListDate),
                    EarliestList = g.Min(x => x.ListDate)
                })
                .FirstOrDefaultAsync(ct)
            : null;
        var lastSyncedAtUtc = bounds?.LastSynced;
        var firstSyncedAtUtc = bounds?.FirstSynced;
        var latestListDate = bounds?.LatestList;
        var earliestListDate = bounds?.EarliestList;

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

    private sealed record DatasetMeta(
        string Key,
        string DisplayName,
        string TableName,
        string JobKey,
        string Category,
        string LatestDateLabel,
        string? DateColumn,
        bool IsJsonTable);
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

/// <summary>数据集分页列表响应。</summary>
public sealed record DatasetPageDto(
    IReadOnlyList<DatasetMonitorDto> Items,
    int Total,
    long TotalRows,
    int Page,
    int PageSize,
    int TotalPages,
    IReadOnlyList<DatasetCategoryDto> Categories);

/// <summary>分类筛选项。</summary>
public sealed record DatasetCategoryDto(string Category, int Count);

/// <summary>单个数据集的监控摘要。</summary>
public sealed record DatasetMonitorDto(
    string Key,
    string DisplayName,
    string Category,
    string TableName,
    string JobKey,
    int TotalCount,
    int ColumnCount,
    string? LatestDate,
    string? EarliestDate,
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
    string Category,
    string TableName,
    string JobKey,
    int TotalCount,
    int ColumnCount,
    string? LatestDate,
    string? EarliestDate,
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
