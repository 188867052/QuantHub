using System.Globalization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using QuantFold.Api.Data;
using QuantFold.Api.Infrastructure;
using QuantFold.Api.Models;
using QuantFold.Api.Security;

namespace QuantFold.Api.Controllers;

/// <summary>API call log management for authorized operators.</summary>
[ApiController]
[Route("api/admin/logs")]
public sealed class AdminLogsController(AppDbContext db) : ControllerBase
{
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

        var total = await query.LongCountAsync(cancellationToken);
        var failedCalls = await query.LongCountAsync(x => !x.Succeeded, cancellationToken);
        var averageDuration = total == 0
            ? 0
            : await query.Select(x => (double?)x.DurationMs).AverageAsync(cancellationToken) ?? 0;
        var todayStartMs = new DateTimeOffset(DateTime.UtcNow.Date, TimeSpan.Zero).ToUnixTimeMilliseconds();
        var callsToday = await query.LongCountAsync(x => x.RequestedAtUnixMs >= todayStartMs, cancellationToken);
        // Grouping is done in memory over the most recent rows: SQLite cannot translate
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
            .Select(x => new ApiLogResponse(
                x.Id,
                x.RequestedAtUtc,
                x.Method,
                x.Path,
                x.QueryString,
                x.RouteTemplate,
                x.StatusCode,
                x.DurationMs,
                x.Succeeded,
                x.UserId,
                x.UserEmail,
                x.ClientIp,
                x.UserAgent,
                x.RequestBody,
                x.ErrorMessage))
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

    [HttpGet("{id:long}")]
    [RequirePermission("logs.manage")]
    public async Task<ActionResult<ApiLogResponse>> GetLog(long id, CancellationToken cancellationToken)
    {
        var log = await db.ApiLogs.AsNoTracking()
            .SingleOrDefaultAsync(x => x.Id == id, cancellationToken);
        if (log is null)
            return NotFound();

        return Ok(new ApiLogResponse(
            log.Id,
            log.RequestedAtUtc,
            log.Method,
            log.Path,
            log.QueryString,
            log.RouteTemplate,
            log.StatusCode,
            log.DurationMs,
            log.Succeeded,
            log.UserId,
            log.UserEmail,
            log.ClientIp,
            log.UserAgent,
            log.RequestBody,
            log.ErrorMessage));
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

        var query = db.ApiLogs.AsQueryable();
        if (olderThanDays > 0)
        {
            var cutoffMs = DateTimeOffset.UtcNow.AddDays(-olderThanDays).ToUnixTimeMilliseconds();
            query = query.Where(x => x.RequestedAtUnixMs < cutoffMs);
        }

        var deleted = await query.ExecuteDeleteAsync(cancellationToken);
        return Ok(new ClearLogsResponse(deleted, olderThanDays));
    }

    /// <summary>Whitelists the sort field and direction; unknown values fall back to newest first.</summary>
    private static (string Field, bool Descending) NormalizeSort(string? sortBy, string? sortDir)
    {
        var field = (sortBy ?? string.Empty).Trim().ToLowerInvariant() switch
        {
            "duration" => "duration",
            "status" => "status",
            "method" => "method",
            "path" => "path",
            "user" => "user",
            "ip" => "ip",
            "id" or "time" or "" => "time",
            _ => "time"
        };
        var descending = (sortDir ?? string.Empty).Trim().ToLowerInvariant() switch
        {
            "asc" => false,
            "desc" => true,
            // Numeric columns read best newest/heaviest first; text columns A→Z.
            _ => field is "time" or "duration" or "status"
        };
        return (field, descending);
    }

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

        var searchFilter = (search ?? string.Empty).Trim();
        if (searchFilter.Length > 0)
            query = query.Where(x =>
                x.Path.Contains(searchFilter) ||
                (x.RouteTemplate != null && x.RouteTemplate.Contains(searchFilter)) ||
                (x.UserEmail != null && x.UserEmail.Contains(searchFilter)) ||
                (x.ClientIp != null && x.ClientIp.Contains(searchFilter)));

        var parseStyles = DateTimeStyles.AssumeUniversal | DateTimeStyles.AdjustToUniversal;
        if (DateTimeOffset.TryParse(from, CultureInfo.InvariantCulture, parseStyles, out var fromUtc))
        {
            var fromMs = fromUtc.ToUnixTimeMilliseconds();
            query = query.Where(x => x.RequestedAtUnixMs >= fromMs);
        }

        var toFilter = (to ?? string.Empty).Trim();
        if (DateTimeOffset.TryParse(toFilter, CultureInfo.InvariantCulture, parseStyles, out var toUtc))
        {
            // A plain date means "through the end of that day".
            var toMs = (toFilter.Length == 10 ? toUtc.AddDays(1) : toUtc).ToUnixTimeMilliseconds();
            query = toFilter.Length == 10
                ? query.Where(x => x.RequestedAtUnixMs < toMs)
                : query.Where(x => x.RequestedAtUnixMs <= toMs);
        }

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
