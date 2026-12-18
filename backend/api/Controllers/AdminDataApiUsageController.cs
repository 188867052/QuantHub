using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using QuantFold.Api.Data;
using QuantFold.Api.Models;
using QuantFold.Api.Security;

namespace QuantFold.Api.Controllers;

/// <summary>
/// Per-customer usage of the public data API shown on the /docs page
/// (GET /api/data/{key}/records), plus the daily quota each customer may consume.
/// </summary>
[ApiController]
[Route("api/admin/data-api-usage")]
[RequirePermission("logs.manage")]
public sealed class AdminDataApiUsageController(AppDbContext db) : ControllerBase
{
    private const int MaxPageSize = 100;
    private const int MaxDailyLimit = 1_000_000;

    [HttpGet]
    public async Task<ActionResult<DataApiUsageResponse>> Get(
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20,
        [FromQuery] string? search = null,
        [FromQuery] bool onlyLimited = false,
        CancellationToken ct = default)
    {
        page = Math.Max(1, page);
        pageSize = Math.Clamp(pageSize, 1, MaxPageSize);
        var todayStartMs = BeijingTodayStartMs();
        var logs = db.DataApiCallLogs.AsNoTracking();

        var grouped = await logs
            .GroupBy(item => item.UserEmail)
            .Select(group => new
            {
                Email = group.Key,
                TodayCalls = group.LongCount(item => item.CalledAtUnixMs >= todayStartMs),
                TotalCalls = group.LongCount(),
                RejectedToday = group.LongCount(
                    item => item.CalledAtUnixMs >= todayStartMs && item.StatusCode == 429),
                LastCalledAtMs = group.Max(item => item.CalledAtUnixMs)
            })
            .ToListAsync(ct);

        var quotas = await db.DataApiQuotas.AsNoTracking()
            .ToDictionaryAsync(item => item.UserEmail, item => item.DailyLimit, ct);

        var filter = (search ?? string.Empty).Trim();
        var customers = grouped
            .Select(item => new
            {
                item.Email,
                item.TodayCalls,
                item.TotalCalls,
                item.RejectedToday,
                item.LastCalledAtMs,
                DailyLimit = item.Email != null && quotas.TryGetValue(item.Email, out var limit) ? limit : 0
            })
            .Where(item => filter.Length == 0
                || (item.Email ?? "匿名调用").Contains(filter, StringComparison.OrdinalIgnoreCase))
            .Where(item => !onlyLimited || item.DailyLimit > 0)
            .OrderByDescending(item => item.TodayCalls)
            .ThenByDescending(item => item.LastCalledAtMs)
            .ToList();

        var total = customers.Count;
        var totalPages = Math.Max(1, (int)Math.Ceiling(total / (double)pageSize));
        page = Math.Min(page, totalPages);
        var items = customers
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(item => new DataApiCustomerUsageDto(
                item.Email ?? "匿名调用",
                item.Email != null,
                item.TodayCalls,
                item.TotalCalls,
                item.RejectedToday,
                item.DailyLimit,
                DateTimeOffset.FromUnixTimeMilliseconds(item.LastCalledAtMs)))
            .ToList();

        var apis = (await logs
                .GroupBy(item => item.ApiKey)
                .Select(group => new
                {
                    Key = group.Key,
                    TodayCalls = group.LongCount(item => item.CalledAtUnixMs >= todayStartMs),
                    TotalCalls = group.LongCount(),
                    RejectedToday = group.LongCount(
                        item => item.CalledAtUnixMs >= todayStartMs && item.StatusCode == 429),
                    LastCalledAtMs = group.Max(item => item.CalledAtUnixMs)
                })
                .ToListAsync(ct))
            .OrderByDescending(item => item.TodayCalls)
            .ThenBy(item => item.Key, StringComparer.Ordinal)
            .Select(item => new DataApiEndpointUsageDto(
                item.Key,
                item.TodayCalls,
                item.TotalCalls,
                item.RejectedToday,
                DateTimeOffset.FromUnixTimeMilliseconds(item.LastCalledAtMs)))
            .ToList();

        var totalCalls = await logs.LongCountAsync(ct);
        var todayCalls = await logs.LongCountAsync(item => item.CalledAtUnixMs >= todayStartMs, ct);
        var rejectedToday = await logs.LongCountAsync(
            item => item.CalledAtUnixMs >= todayStartMs && item.StatusCode == 429, ct);
        var lastCalledAt = await logs
            .OrderByDescending(item => item.Id)
            .Select(item => (DateTimeOffset?)item.CalledAtUtc)
            .FirstOrDefaultAsync(ct);

        return Ok(new DataApiUsageResponse(
            new DataApiUsageOverviewDto(
                todayCalls,
                totalCalls,
                grouped.Count(item => item.TodayCalls > 0),
                rejectedToday,
                quotas.Count(item => item.Value > 0),
                lastCalledAt),
            new DataApiCustomerUsagePageDto(items, total, page, pageSize),
            apis));
    }

    /// <summary>Create or update one customer's daily allowance (0 = unlimited).</summary>
    [HttpPut("quotas")]
    public async Task<ActionResult<DataApiQuotaDto>> SaveQuota(
        [FromBody] SaveDataApiQuotaRequest request,
        CancellationToken ct)
    {
        var email = (request.Email ?? string.Empty).Trim().ToLowerInvariant();
        if (email.Length == 0)
            return BadRequest(new { message = "请填写客户邮箱。" });
        if (request.DailyLimit is < 0 or > MaxDailyLimit)
            return BadRequest(new { message = $"每日上限须在 0–{MaxDailyLimit} 之间（0 表示不限）。" });

        var exists = await db.Users.AnyAsync(user => user.Email == email, ct);
        if (!exists)
            return NotFound(new { message = "没有找到该客户账户。" });

        var quota = await db.DataApiQuotas.FirstOrDefaultAsync(item => item.UserEmail == email, ct);
        if (quota is null)
        {
            quota = new DataApiQuota { UserEmail = email, DailyLimit = request.DailyLimit };
            db.DataApiQuotas.Add(quota);
        }
        else
        {
            quota.DailyLimit = request.DailyLimit;
        }
        quota.UpdatedAtUtc = DateTimeOffset.UtcNow;
        await db.SaveChangesAsync(ct);

        return Ok(new DataApiQuotaDto(quota.UserEmail, quota.DailyLimit, quota.UpdatedAtUtc));
    }

    /// <summary>Quota windows reset at 00:00 Beijing time.</summary>
    private static long BeijingTodayStartMs()
    {
        var now = DateTimeOffset.UtcNow.AddHours(8);
        return new DateTimeOffset(now.Year, now.Month, now.Day, 0, 0, 0, TimeSpan.FromHours(8))
            .ToUniversalTime()
            .ToUnixTimeMilliseconds();
    }
}

public sealed record SaveDataApiQuotaRequest(string? Email, int DailyLimit);

public sealed record DataApiQuotaDto(string UserEmail, int DailyLimit, DateTimeOffset UpdatedAtUtc);

public sealed record DataApiUsageOverviewDto(
    long TodayCalls,
    long TotalCalls,
    int TodayCustomers,
    long RejectedToday,
    int LimitedCustomers,
    DateTimeOffset? LastCalledAtUtc);

/// <summary>One row per customer (Email = "匿名调用" collects unauthenticated calls).</summary>
public sealed record DataApiCustomerUsageDto(
    string Email,
    bool SignedIn,
    long TodayCalls,
    long TotalCalls,
    long RejectedToday,
    int DailyLimit,
    DateTimeOffset LastCalledAtUtc);

public sealed record DataApiCustomerUsagePageDto(
    IReadOnlyList<DataApiCustomerUsageDto> Items,
    int Total,
    int Page,
    int PageSize);

public sealed record DataApiEndpointUsageDto(
    string Key,
    long TodayCalls,
    long TotalCalls,
    long RejectedToday,
    DateTimeOffset LastCalledAtUtc);

public sealed record DataApiUsageResponse(
    DataApiUsageOverviewDto Overview,
    DataApiCustomerUsagePageDto Customers,
    IReadOnlyList<DataApiEndpointUsageDto> Apis);
