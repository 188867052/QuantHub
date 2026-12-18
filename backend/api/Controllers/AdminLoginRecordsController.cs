using System.Globalization;
using System.Text.Json;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using QuantFold.Api.Data;
using QuantFold.Api.Infrastructure;
using QuantFold.Api.Models;
using QuantFold.Api.Security;

namespace QuantFold.Api.Controllers;

[ApiController]
[Route("api/admin/login-records")]
public sealed class AdminLoginRecordsController(AppDbContext db) : ControllerBase
{
    [HttpGet]
    [RequirePermission("logs.manage")]
    public async Task<ActionResult<LoginRecordPageResponse>> GetLoginRecords(
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20,
        [FromQuery] string? search = null,
        [FromQuery] string? result = null,
        [FromQuery] string? from = null,
        [FromQuery] string? to = null,
        CancellationToken cancellationToken = default)
    {
        (page, pageSize) = Paging.Normalize(page, pageSize);
        var query = db.ApiLogs.AsNoTracking()
            .Where(log => log.Method == "POST" && log.Path == "/api/auth/login");

        switch ((result ?? string.Empty).Trim().ToLowerInvariant())
        {
            case "success":
                query = query.Where(log => log.Succeeded);
                break;
            case "failed":
                query = query.Where(log => !log.Succeeded);
                break;
        }

        var searchFilter = (search ?? string.Empty).Trim();
        if (searchFilter.Length > 0)
        {
            query = query.Where(log =>
                (log.UserEmail != null && log.UserEmail.Contains(searchFilter)) ||
                (log.RequestBody != null && log.RequestBody.Contains(searchFilter)) ||
                (log.ClientIp != null && log.ClientIp.Contains(searchFilter)) ||
                (log.UserAgent != null && log.UserAgent.Contains(searchFilter)));
        }

        var parseStyles = DateTimeStyles.AssumeUniversal | DateTimeStyles.AdjustToUniversal;
        if (DateTimeOffset.TryParse(from, CultureInfo.InvariantCulture, parseStyles, out var fromUtc))
        {
            var fromMs = fromUtc.ToUnixTimeMilliseconds();
            query = query.Where(log => log.RequestedAtUnixMs >= fromMs);
        }

        var toFilter = (to ?? string.Empty).Trim();
        if (DateTimeOffset.TryParse(toFilter, CultureInfo.InvariantCulture, parseStyles, out var toUtc))
        {
            var toMs = (toFilter.Length == 10 ? toUtc.AddDays(1) : toUtc).ToUnixTimeMilliseconds();
            query = toFilter.Length == 10
                ? query.Where(log => log.RequestedAtUnixMs < toMs)
                : query.Where(log => log.RequestedAtUnixMs <= toMs);
        }

        var (todayStartMs, tomorrowStartMs) = GetBeijingTodayRange();
        var todayLoginAttempts = await db.ApiLogs.AsNoTracking()
            .Where(log => log.Method == "POST"
                && log.Path == "/api/auth/login"
                && log.Succeeded
                && log.RequestedAtUnixMs >= todayStartMs
                && log.RequestedAtUnixMs < tomorrowStartMs)
            .Select(log => new { log.UserEmail, log.RequestBody })
            .ToListAsync(cancellationToken);
        var todayLoginUsers = todayLoginAttempts
            .Select(log => log.UserEmail ?? ExtractEmail(log.RequestBody))
            .Where(email => !string.IsNullOrWhiteSpace(email))
            .Select(email => email!.Trim())
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .Count();

        var total = await query.LongCountAsync(cancellationToken);
        var records = await query
            .OrderByDescending(log => log.Id)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(log => new
            {
                log.Id,
                log.RequestedAtUtc,
                log.Succeeded,
                log.StatusCode,
                log.DurationMs,
                log.UserEmail,
                log.ClientIp,
                log.UserAgent,
                log.RequestBody
            })
            .ToListAsync(cancellationToken);

        var items = records.Select(log => new LoginRecordResponse(
            log.Id,
            log.RequestedAtUtc,
            log.UserEmail ?? ExtractEmail(log.RequestBody),
            log.Succeeded,
            log.StatusCode,
            log.DurationMs,
            log.ClientIp,
            log.UserAgent)).ToArray();

        return Ok(new LoginRecordPageResponse(items, total, page, pageSize, todayLoginUsers));
    }

    private static (long StartMs, long EndMs) GetBeijingTodayRange()
    {
        var offset = TimeSpan.FromHours(8);
        var now = DateTimeOffset.UtcNow.ToOffset(offset);
        var start = new DateTimeOffset(now.Year, now.Month, now.Day, 0, 0, 0, offset);
        return (start.ToUnixTimeMilliseconds(), start.AddDays(1).ToUnixTimeMilliseconds());
    }

    private static string? ExtractEmail(string? requestBody)
    {
        if (string.IsNullOrWhiteSpace(requestBody))
            return null;

        try
        {
            using var document = JsonDocument.Parse(requestBody);
            return document.RootElement.TryGetProperty("email", out var email) &&
                   email.ValueKind == JsonValueKind.String
                ? email.GetString()?.Trim()
                : null;
        }
        catch (JsonException)
        {
            return null;
        }
    }
}

/// <summary>A successful or failed user sign-in attempt.</summary>
public sealed record LoginRecordResponse(
    long Id,
    DateTimeOffset RequestedAtUtc,
    string? Email,
    bool Succeeded,
    int StatusCode,
    long DurationMs,
    string? ClientIp,
    string? UserAgent);

/// <summary>Page of matching user sign-in attempts.</summary>
public sealed record LoginRecordPageResponse(
    IReadOnlyList<LoginRecordResponse> Items,
    long Total,
    int Page,
    int PageSize,
    int TodayLoginUsers);
