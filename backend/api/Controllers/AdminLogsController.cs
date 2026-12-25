using AutoMapper;
using AutoMapper.QueryableExtensions;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using QuantHub.Api.Data;
using QuantHub.Api.Infrastructure;
using QuantHub.Api.Models;
using QuantHub.Api.Monitoring;
using QuantHub.Api.Security;

namespace QuantHub.Api.Controllers;

/// <summary>API call log management for authorized operators.</summary>
[ApiController]
[Route("api/admin/logs")]
public sealed class AdminLogsController(AppDbContext db, IMapper mapper, ApiLogWriter logWriter) : ControllerBase
{
    private const long SlowThresholdMs = 1000;

    [HttpGet]
    [RequirePermission("logs.manage")]
    public async Task<ActionResult<ApiLogPageResponse>> GetLogs(
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20,
        [FromQuery] string? method = null,
        [FromQuery] string? result = null,
        [FromQuery] string? search = null,
        [FromQuery] string? from = null,
        [FromQuery] string? to = null,
        [FromQuery] string? sortBy = null,
        [FromQuery] string? sortDir = null,
        CancellationToken cancellationToken = default)
    {
        (page, pageSize) = Paging.Normalize(page, pageSize);
        var query = BuildQuery(method, result, search, from, to);
        var (sortField, descending) = NormalizeSort(sortBy, sortDir);
        var ordered = ApplyOrder(query, sortField, descending);

        // 四个聚合值合并为一次往返：SQL Server 把条件 Count 翻译成 SUM(CASE WHEN ...)，
        // 相比原先四次独立 COUNT/AVERAGE 查询，减少三次数据库往返。
        var todayStartMs = BeijingTime.TodayStartMs;
        var stats = await query
            .GroupBy(_ => 1)
            .Select(g => new
            {
                Total = g.LongCount(),
                Failed = g.LongCount(x => !x.Succeeded),
                Average = g.Average(x => (double?)x.DurationMs),
                Today = g.LongCount(x => x.RequestedAtUnixMs >= todayStartMs)
            })
            .FirstOrDefaultAsync(cancellationToken);
        var total = stats?.Total ?? 0;
        var failedCalls = stats?.Failed ?? 0;
        var averageDuration = stats?.Average ?? 0;
        var callsToday = stats?.Today ?? 0;
        // Grouping is done in memory over the most recent rows: SQL Server cannot translate
        // a GroupBy key built from COALESCE(RouteTemplate, Path).
        var recentEndpoints = await query
            .OrderByDescending(x => x.Id)
            .Take(500)
            .Select(x => new { x.RouteTemplate, x.Path })
            .ToListAsync(cancellationToken);
        var topEndpoints = recentEndpoints
            .GroupBy(x => x.RouteTemplate ?? x.Path)
            .Select(group => new ApiLogEndpointStat(group.Key, group.Count()))
            .OrderByDescending(item => item.Count)
            .Take(5)
            .ToArray();

        var items = await ordered
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ProjectTo<ApiLogResponse>(mapper.ConfigurationProvider)
            .ToListAsync(cancellationToken);

        return Ok(new ApiLogPageResponse(
            items,
            total,
            page,
            pageSize,
            new ApiLogStatsResponse(total, failedCalls, Math.Round(averageDuration, 1), callsToday, topEndpoints),
            sortField,
            descending ? "desc" : "asc"));
    }

    /// <summary>Aggregated response-time statistics grouped by API route, for spotting slow pages/endpoints.</summary>
    [HttpGet("performance")]
    [RequirePermission("logs.manage")]
    public async Task<ActionResult<ApiPerformanceResponse>> GetPerformance(
        [FromQuery] string? from = null,
        [FromQuery] string? to = null,
        [FromQuery] string? search = null,
        [FromQuery] string? sortBy = null,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20,
        CancellationToken cancellationToken = default)
    {
        (page, pageSize) = Paging.Normalize(page, pageSize);
        var now = DateTimeOffset.UtcNow;
        var effectiveFrom = string.IsNullOrWhiteSpace(from) ? now.AddDays(-7).ToString("o") : from;

        var query = db.ApiLogs.AsNoTracking().AsQueryable();
        query = TimeRangeFilter.Apply(query, effectiveFrom, to, x => x.RequestedAtUnixMs);

        var term = (search ?? string.Empty).Trim();
        if (term.Length > 0)
            query = query.Where(x =>
                x.Path.Contains(term) ||
                (x.RouteTemplate != null && x.RouteTemplate.Contains(term)));

        var slowRequests = await query
            .OrderByDescending(x => x.DurationMs)
            .Take(20)
            .Select(x => new ApiPerformanceSlowRequest(
                x.RequestedAtUtc, x.Method, x.RouteTemplate ?? x.Path, x.QueryString, x.DurationMs,
                x.StatusCode, x.UserEmail))
            .ToListAsync(cancellationToken);

        // Percentiles need the durations in memory. Cap the sample so a huge log table
        // cannot turn this admin page into a memory problem.
        const int maxSample = 200_000;
        var rows = await query
            .OrderByDescending(x => x.RequestedAtUnixMs)
            .Take(maxSample)
            .Select(x => new PerformanceLogRow(
                x.Method, x.RouteTemplate ?? x.Path, x.DurationMs, x.Succeeded, x.RequestedAtUtc))
            .ToListAsync(cancellationToken);

        var allDurations = rows.Select(x => x.DurationMs).OrderBy(x => x).ToList();
        var summary = new ApiPerformanceSummary(
            rows.Count,
            rows.Count(x => !x.Succeeded),
            allDurations.Count == 0 ? 0 : Math.Round(allDurations.Average(), 1),
            Percentile(allDurations, 0.50),
            Percentile(allDurations, 0.95),
            Percentile(allDurations, 0.99),
            allDurations.Count == 0 ? 0 : allDurations[^1],
            allDurations.Count(x => x >= SlowThresholdMs));

        var endpoints = rows
            .GroupBy(x => new { x.Method, Path = NormalizeRoute(x.Path) })
            .Select(group =>
            {
                var durations = group.Select(x => x.DurationMs).OrderBy(x => x).ToList();
                return new ApiPerformanceEndpoint(
                    group.Key.Method,
                    group.Key.Path,
                    group.Count(),
                    group.Count(x => !x.Succeeded),
                    Math.Round(durations.Average(), 1),
                    Percentile(durations, 0.50),
                    Percentile(durations, 0.95),
                    Percentile(durations, 0.99),
                    durations[^1],
                    group.Max(x => x.RequestedAtUtc));
            })
            .ToList();

        var ordered = (sortBy ?? string.Empty).Trim().ToLowerInvariant() switch
        {
            "avg" => endpoints.OrderByDescending(x => x.AverageMs).ThenByDescending(x => x.P95Ms),
            "max" => endpoints.OrderByDescending(x => x.MaxMs).ThenByDescending(x => x.P95Ms),
            "p50" => endpoints.OrderByDescending(x => x.P50Ms).ThenByDescending(x => x.P95Ms),
            "count" => endpoints.OrderByDescending(x => x.Calls).ThenByDescending(x => x.P95Ms),
            _ => endpoints.OrderByDescending(x => x.P95Ms).ThenByDescending(x => x.Calls)
        };

        var allEndpoints = ordered.ToArray();
        var total = allEndpoints.Length;
        page = Paging.ClampPage(page, total, pageSize);
        var pagedEndpoints = allEndpoints
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToArray();

        return Ok(new ApiPerformanceResponse(
            summary, pagedEndpoints, slowRequests,
            rows.Count >= maxSample, effectiveFrom, to,
            total, page, pageSize, Paging.TotalPages(total, pageSize)));
    }

    [HttpGet("{id:long}")]
    [RequirePermission("logs.manage")]
    public async Task<ActionResult<ApiLogResponse>> GetLog(long id, CancellationToken cancellationToken)
    {
        var log = await db.ApiLogs.AsNoTracking()
            .SingleOrDefaultAsync(x => x.Id == id, cancellationToken);
        if (log is null)
            return NotFound();

        return Ok(mapper.Map<ApiLogResponse>(log));
    }

    /// <summary>Deletes logs older than N days; 0 removes the whole log table.</summary>
    [HttpDelete("clear")]
    [RequirePermission("logs.manage")]
    public async Task<ActionResult<ClearLogsResponse>> Clear(
        [FromQuery] int olderThanDays = 30,
        CancellationToken cancellationToken = default)
    {
        if (olderThanDays is < 0 or > 3650)
            return BadRequest(new { message = "清理天数需在 0 到 3650 之间。" });

        // A full reset must also drop logs queued by the background writer, otherwise
        // requests made just before the clear reappear in the fresh statistics.
        if (olderThanDays == 0)
            await logWriter.ClearPendingAsync(cancellationToken);

        var query = db.ApiLogs.AsQueryable();
        if (olderThanDays > 0)
        {
            var cutoffMs = DateTimeOffset.UtcNow.AddDays(-olderThanDays).ToUnixTimeMilliseconds();
            query = query.Where(x => x.RequestedAtUnixMs < cutoffMs);
        }

        var deleted = await query.ExecuteDeleteAsync(cancellationToken);
        return Ok(new ClearLogsResponse(deleted, olderThanDays));
    }

    private static string NormalizeRoute(string route)
        => string.IsNullOrWhiteSpace(route) ? "/" : route;

    private static long Percentile(IReadOnlyList<long> sorted, double fraction)
    {
        if (sorted.Count == 0) return 0;
        var index = (int)Math.Ceiling(fraction * sorted.Count) - 1;
        return sorted[Math.Clamp(index, 0, sorted.Count - 1)];
    }

    private sealed record PerformanceLogRow(
        string Method, string Path, long DurationMs, bool Succeeded, DateTimeOffset RequestedAtUtc);

    /// <summary>Whitelists the sort field and direction; unknown values fall back to newest first.</summary>
    private static (string Field, bool Descending) NormalizeSort(string? sortBy, string? sortDir)
        => SortSpec.Normalize(sortBy, sortDir,
            field => field switch
            {
                "duration" => "duration",
                "status" => "status",
                "method" => "method",
                "path" => "path",
                "user" => "user",
                "ip" => "ip",
                _ => "time"
            },
            "time", "duration", "status");

    private static IOrderedQueryable<ApiLog> ApplyOrder(IQueryable<ApiLog> query, string field, bool descending)
    {
        IOrderedQueryable<ApiLog> ordered = field switch
        {
            "duration" => descending ? query.OrderByDescending(x => x.DurationMs) : query.OrderBy(x => x.DurationMs),
            "status" => descending ? query.OrderByDescending(x => x.StatusCode) : query.OrderBy(x => x.StatusCode),
            "method" => descending ? query.OrderByDescending(x => x.Method) : query.OrderBy(x => x.Method),
            "path" => descending ? query.OrderByDescending(x => x.Path) : query.OrderBy(x => x.Path),
            "user" => descending ? query.OrderByDescending(x => x.UserEmail) : query.OrderBy(x => x.UserEmail),
            "ip" => descending ? query.OrderByDescending(x => x.ClientIp) : query.OrderBy(x => x.ClientIp),
            _ => descending ? query.OrderByDescending(x => x.RequestedAtUnixMs) : query.OrderBy(x => x.RequestedAtUnixMs)
        };

        // Id is a stable tie-breaker so paging never repeats or skips rows with equal keys.
        return descending
            ? ordered.ThenByDescending(x => x.Id)
            : ordered.ThenBy(x => x.Id);
    }

    private IQueryable<ApiLog> BuildQuery(
        string? method,
        string? result,
        string? search,
        string? from,
        string? to)
    {
        var query = db.ApiLogs.AsNoTracking().AsQueryable();

        var methodFilter = (method ?? string.Empty).Trim();
        if (methodFilter.Length > 0)
            query = query.Where(x => x.Method == methodFilter.ToUpperInvariant());

        switch ((result ?? string.Empty).Trim().ToLowerInvariant())
        {
            case "success":
                query = query.Where(x => x.Succeeded);
                break;
            case "failed":
                query = query.Where(x => !x.Succeeded);
                break;
        }

        var searchFilter = search.SearchTerm();
        if (searchFilter.Length > 0)
            query = query.Where(x =>
                x.Path.Contains(searchFilter) ||
                (x.RouteTemplate != null && x.RouteTemplate.Contains(searchFilter)) ||
                (x.UserEmail != null && x.UserEmail.Contains(searchFilter)) ||
                (x.ClientIp != null && x.ClientIp.Contains(searchFilter)));

        query = TimeRangeFilter.Apply(query, from, to, x => x.RequestedAtUnixMs);
        return query;
    }
}

/// <summary>A single API call log row.</summary>
public sealed record ApiLogResponse(
    long Id,
    DateTimeOffset RequestedAtUtc,
    string Method,
    string Path,
    string? QueryString,
    string? RouteTemplate,
    int StatusCode,
    long DurationMs,
    bool Succeeded,
    int? UserId,
    string? UserEmail,
    string? ClientIp,
    string? UserAgent,
    string? RequestBody,
    string? ErrorMessage);

/// <summary>Aggregated numbers for the current filter.</summary>
public sealed record ApiLogStatsResponse(
    long TotalCalls,
    long FailedCalls,
    double AverageDurationMs,
    long CallsToday,
    IReadOnlyList<ApiLogEndpointStat> TopEndpoints);

/// <summary>Most frequently called endpoints.</summary>
public sealed record ApiLogEndpointStat(string Path, int Count);

/// <summary>Paged log list with its statistics.</summary>
public sealed record ApiLogPageResponse(
    IReadOnlyList<ApiLogResponse> Items,
    long Total,
    int Page,
    int PageSize,
    ApiLogStatsResponse Stats,
    string SortBy,
    string SortDir);

/// <summary>Result of a log cleanup.</summary>
public sealed record ClearLogsResponse(int Deleted, int OlderThanDays);

/// <summary>Overall response-time summary for the selected time window.</summary>
public sealed record ApiPerformanceSummary(
    long TotalCalls,
    long FailedCalls,
    double AverageMs,
    long P50Ms,
    long P95Ms,
    long P99Ms,
    long MaxMs,
    long SlowCalls);

/// <summary>Response-time distribution for one API route.</summary>
public sealed record ApiPerformanceEndpoint(
    string Method,
    string Path,
    long Calls,
    long FailedCalls,
    double AverageMs,
    long P50Ms,
    long P95Ms,
    long P99Ms,
    long MaxMs,
    DateTimeOffset LastSeenAtUtc);

/// <summary>One of the slowest individual requests in the window.</summary>
public sealed record ApiPerformanceSlowRequest(
    DateTimeOffset RequestedAtUtc,
    string Method,
    string Path,
    string? QueryString,
    long DurationMs,
    int StatusCode,
    string? UserEmail);

/// <summary>Performance page payload. Endpoints are paginated; summary and slow requests cover the whole window.</summary>
public sealed record ApiPerformanceResponse(
    ApiPerformanceSummary Summary,
    IReadOnlyList<ApiPerformanceEndpoint> Endpoints,
    IReadOnlyList<ApiPerformanceSlowRequest> SlowRequests,
    bool Truncated,
    string From,
    string? To,
    int Total = 0,
    int Page = 1,
    int PageSize = 20,
    int TotalPages = 1);
