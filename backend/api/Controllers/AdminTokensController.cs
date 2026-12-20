using System.Globalization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using QuantFold.Api.Data;
using QuantFold.Api.Infrastructure;
using QuantFold.Api.Models;
using QuantFold.Api.Security;
using QuantFold.Api.Services.Sync;

namespace QuantFold.Api.Controllers;

[ApiController]
[Route("api/admin/tokens")]
[RequirePermission("system.variables.manage")]
public sealed class AdminTokensController(
    AppDbContext db,
    SystemVariableService variables,
    TushareClient tushareClient,
    LixingerClient lixingerClient) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<TokenManagementStatusDto>> Get(CancellationToken ct)
        => Ok(await GetStatusAsync(ct));

    /// <summary>理杏仁凭据状态（令牌/账号/密码均脱敏）。</summary>
    [HttpGet("lixinger")]
    public async Task<ActionResult<LixingerStatusDto>> GetLixinger(CancellationToken ct)
    {
        var connection = await variables.GetLixingerConnectionAsync(ct);
        return Ok(new LixingerStatusDto(
            connection.BaseUrl,
            SystemVariableService.Mask(connection.Token),
            SystemVariableService.Mask(connection.Account),
            SystemVariableService.Mask(connection.Password),
            !string.IsNullOrWhiteSpace(connection.Token),
            !string.IsNullOrWhiteSpace(connection.Account),
            !string.IsNullOrWhiteSpace(connection.Password),
            connection.RequestsPerSecond));
    }

    /// <summary>保存理杏仁凭据。留空的字段表示保留原值；clear* 为真表示清除。</summary>
    [HttpPut("lixinger")]
    public async Task<ActionResult<LixingerStatusDto>> SaveLixinger(
        [FromBody] SaveLixingerCredentialsRequest request,
        CancellationToken ct)
    {
        if (request.Token?.Length > 4096 || request.Account?.Length > 256 || request.Password?.Length > 1024)
            return BadRequest(new { message = "凭据字段长度超出限制。" });

        async Task SaveOrClear(string key, string? value, bool clear, string type, string description)
        {
            if (clear)
                await variables.DeleteAsync(key, ct);
            else if (!string.IsNullOrWhiteSpace(value))
                await variables.SetAsync(key, value.Trim(), type, description, isSecret: true, ct);
        }

        await SaveOrClear(SystemVariableKeys.LixingerToken, request.Token, request.ClearToken,
            "string", "理杏仁开放平台 Token");
        await SaveOrClear(SystemVariableKeys.LixingerAccount, request.Account, request.ClearAccount,
            "string", "理杏仁开放平台登录账号");
        await SaveOrClear(SystemVariableKeys.LixingerPassword, request.Password, request.ClearPassword,
            "string", "理杏仁开放平台登录密码");

        if (request.RequestsPerSecond.HasValue)
            await SaveRateLimitAsync(SystemVariableKeys.LixingerRequestsPerSecond, request.RequestsPerSecond.Value, ct);

        var connection = await variables.GetLixingerConnectionAsync(ct);
        return Ok(new LixingerStatusDto(
            connection.BaseUrl,
            SystemVariableService.Mask(connection.Token),
            SystemVariableService.Mask(connection.Account),
            SystemVariableService.Mask(connection.Password),
            !string.IsNullOrWhiteSpace(connection.Token),
            !string.IsNullOrWhiteSpace(connection.Account),
            !string.IsNullOrWhiteSpace(connection.Password),
            connection.RequestsPerSecond));
    }

    /// <summary>用理杏仁 Token 调用 cn/company 首页验证连通性。</summary>
    [HttpPost("lixinger/check")]
    public async Task<ActionResult<TokenCheckResultDto>> CheckLixinger(CancellationToken ct)
    {
        var connection = await variables.GetLixingerConnectionAsync(ct);
        if (string.IsNullOrWhiteSpace(connection.Token))
            return BadRequest(new { message = "尚未配置理杏仁 Token。" });

        try
        {
            // 同上：检测用短超时，防止理杏仁接口挂起时长时间无响应。
            var checkConnection = connection with { TimeoutSeconds = 15 };
            var result = await lixingerClient.QueryCompanyPageAsync(checkConnection, 0, ct);
            return Ok(new TokenCheckResultDto(
                "valid",
                $"理杏仁 cn/company 调用成功，共 {result.Total} 家公司，首页返回 {result.Rows.Count} 行。",
                DateTimeOffset.UtcNow));
        }
        catch (InvalidOperationException error)
        {
            return Ok(new TokenCheckResultDto("unverified", error.Message, DateTimeOffset.UtcNow));
        }
    }

    [HttpPut]
    public async Task<ActionResult<TokenManagementStatusDto>> Save(
        [FromBody] SaveTushareTokenRequest request,
        CancellationToken ct)
    {
        if (request.Token?.Length > 4096)
            return BadRequest(new { message = "Token 最长不能超过 4096 个字符。" });

        if (!string.IsNullOrWhiteSpace(request.Token))
        {
            await variables.SetAsync(
                SystemVariableKeys.TushareToken,
                request.Token.Trim(),
                "string",
                "Tushare 接口访问 token",
                isSecret: true,
                ct);
        }

        if (request.RequestsPerSecond.HasValue)
            await SaveRateLimitAsync(SystemVariableKeys.TushareRequestsPerSecond, request.RequestsPerSecond.Value, ct);

        if (request.ClearExpiry)
        {
            await variables.DeleteAsync(SystemVariableKeys.TushareTokenExpiresAtUtc, ct);
        }
        else if (!string.IsNullOrWhiteSpace(request.ExpiresAtUtc))
        {
            if (!DateTimeOffset.TryParse(
                    request.ExpiresAtUtc,
                    CultureInfo.InvariantCulture,
                    DateTimeStyles.AssumeUniversal,
                    out var expiresAt))
                return BadRequest(new { message = "Token 失效时间格式无效。" });

            await variables.SetAsync(
                SystemVariableKeys.TushareTokenExpiresAtUtc,
                expiresAt.ToUniversalTime().ToString("O", CultureInfo.InvariantCulture),
                "datetime",
                "Tushare Token 预计失效时间（人工维护）",
                isSecret: false,
                ct);
        }

        return Ok(await GetStatusAsync(ct));
    }

    [HttpPost("check")]
    public async Task<ActionResult<TokenCheckResultDto>> Check(CancellationToken ct)
    {
        var connection = await variables.GetTushareConnectionAsync(ct);
        if (string.IsNullOrWhiteSpace(connection.Token))
            return BadRequest(new { message = "尚未配置 Tushare Token。" });

        try
        {
            var beijingToday = BeijingTime.TodayStamp;
            // 检测只验证 token 可用性，用短超时避免外部接口挂起时长时间无响应；
            // 正常网络往返（<1s）不受影响，限流仍按配置速率生效。
            var checkConnection = connection with { TimeoutSeconds = 15 };
            await tushareClient.QueryAllAsync(
                "trade_cal",
                new Dictionary<string, object?>
                {
                    ["exchange"] = "SSE",
                    ["start_date"] = beijingToday,
                    ["end_date"] = beijingToday
                },
                checkConnection,
                ct,
                source: "token-check");

            return Ok(new TokenCheckResultDto(
                "valid",
                "Tushare 测试接口调用成功。",
                DateTimeOffset.UtcNow));
        }
        catch (InvalidOperationException error)
        {
            return Ok(new TokenCheckResultDto(
                "unverified",
                error.Message,
                DateTimeOffset.UtcNow));
        }
    }

    /// <summary>Paged call log so the quota consumption can be audited per request.</summary>
    [HttpGet("calls")]
    public async Task<ActionResult<TokenCallPageDto>> GetCalls(
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20,
        [FromQuery] string? apiName = null,
        [FromQuery] bool onlyFailed = false,
        CancellationToken ct = default)
    {
        (page, pageSize) = Paging.Normalize(page, pageSize);

        var query = db.TushareApiCalls.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(apiName))
        {
            var filter = apiName.Trim();
            query = query.Where(call => call.ApiName == filter);
        }
        if (onlyFailed)
            query = query.Where(call => !call.Success);

        var total = await query.LongCountAsync(ct);
        page = Paging.ClampPage(page, (int)total, pageSize);

        var items = await query
            .OrderByDescending(call => call.Id)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(call => new TokenCallDto(
                call.Id,
                call.ApiName,
                call.Source,
                call.Success,
                call.Rows,
                call.DurationMs,
                call.CalledAtUtc,
                call.ErrorMessage))
            .ToListAsync(ct);

        return Ok(new TokenCallPageDto(items, total, page, pageSize));
    }

    private async Task<TokenManagementStatusDto> GetStatusAsync(CancellationToken ct)
    {
        var connection = await variables.GetTushareConnectionAsync(ct);
        var expiry = await variables.GetAsync(SystemVariableKeys.TushareTokenExpiresAtUtc, ct);
        return new TokenManagementStatusDto(
            connection.BaseUrl,
            SystemVariableService.Mask(connection.Token),
            !string.IsNullOrWhiteSpace(connection.Token),
            expiry?.VariableValue,
            connection.RequestsPerSecond,
            await BuildUsageAsync(ct));
    }

    /// <summary>
    /// Quota snapshot: Tushare resets its free-tier counters on the Beijing calendar day,
    /// so "today" starts at 00:00 UTC+8. Limits come from the system variables
    /// Tushare.DailyCallLimit / Tushare.MinuteCallLimit (0 or missing means unlimited).
    /// </summary>
    private async Task<TokenUsageDto> BuildUsageAsync(CancellationToken ct)
    {
        var nowMs = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();
        var todayStartMs = BeijingTime.TodayStartMs;
        var minuteStartMs = nowMs - 60_000;
        var hourStartMs = nowMs - 3_600_000;

        var calls = db.TushareApiCalls.AsNoTracking();
        var totalCalls = await calls.LongCountAsync(ct);
        var callsToday = await calls.LongCountAsync(call => call.CalledAtUnixMs >= todayStartMs, ct);
        var callsLastMinute = await calls.LongCountAsync(call => call.CalledAtUnixMs >= minuteStartMs, ct);
        var callsLastHour = await calls.LongCountAsync(call => call.CalledAtUnixMs >= hourStartMs, ct);
        var failedToday = await calls.LongCountAsync(
            call => call.CalledAtUnixMs >= todayStartMs && !call.Success, ct);
        var lastCalledAt = await calls
            .OrderByDescending(call => call.Id)
            .Select(call => (DateTimeOffset?)call.CalledAtUtc)
            .FirstOrDefaultAsync(ct);

        var breakdown = (await calls
                .Where(call => call.CalledAtUnixMs >= todayStartMs)
                .GroupBy(call => call.ApiName)
                .Select(group => new
                {
                    ApiName = group.Key,
                    Calls = group.LongCount(),
                    Failed = group.LongCount(call => !call.Success),
                    LastCalledAtMs = group.Max(call => call.CalledAtUnixMs)
                })
                .ToListAsync(ct))
            .OrderByDescending(item => item.Calls)
            .ThenBy(item => item.ApiName, StringComparer.Ordinal)
            .Take(10)
            .Select(item => new TokenApiUsageDto(
                item.ApiName,
                item.Calls,
                item.Failed,
                DateTimeOffset.FromUnixTimeMilliseconds(item.LastCalledAtMs)))
            .ToList();

        var dailyLimit = await ReadLimitAsync(SystemVariableKeys.TushareDailyCallLimit, ct);
        var minuteLimit = await ReadLimitAsync(SystemVariableKeys.TushareMinuteCallLimit, ct);

        return new TokenUsageDto(
            totalCalls,
            callsToday,
            callsLastMinute,
            callsLastHour,
            failedToday,
            lastCalledAt,
            dailyLimit,
            minuteLimit,
            dailyLimit > 0 ? (int)Math.Max(0, dailyLimit - callsToday) : null,
            minuteLimit > 0 ? (int)Math.Max(0, minuteLimit - callsLastMinute) : null,
            breakdown);
    }

    private async Task<int> ReadLimitAsync(string name, CancellationToken ct)
    {
        var variable = await variables.GetAsync(name, ct);
        return variable != null
            && int.TryParse(variable.VariableValue, NumberStyles.Integer, CultureInfo.InvariantCulture, out var value)
            && value > 0
                ? Math.Min(value, 10_000_000)
                : 0;
    }

    /// <summary>保存每秒访问次数；超出范围回退到默认 2 次/秒。</summary>
    private Task SaveRateLimitAsync(string name, int requestsPerSecond, CancellationToken ct)
        => variables.SetAsync(
            name,
            ApiRateLimiter.Normalize(requestsPerSecond).ToString(CultureInfo.InvariantCulture),
            "int",
            "接口调用限流：每秒访问次数",
            isSecret: false,
            ct);
}

public sealed record SaveTushareTokenRequest(
    string? Token, string? ExpiresAtUtc, bool ClearExpiry, int? RequestsPerSecond = null);

public sealed record SaveLixingerCredentialsRequest(
    string? Token,
    string? Account,
    string? Password,
    bool ClearToken,
    bool ClearAccount,
    bool ClearPassword,
    int? RequestsPerSecond = null);

public sealed record LixingerStatusDto(
    string BaseUrl,
    string MaskedToken,
    string MaskedAccount,
    string MaskedPassword,
    bool TokenConfigured,
    bool AccountConfigured,
    bool PasswordConfigured,
    int RequestsPerSecond);

public sealed record TokenManagementStatusDto(
    string BaseUrl,
    string MaskedToken,
    bool TokenConfigured,
    string? ExpiresAtUtc,
    int RequestsPerSecond,
    TokenUsageDto Usage);

/// <summary>Quota snapshot for the Tushare token (limits are 0 when not configured).</summary>
public sealed record TokenUsageDto(
    long TotalCalls,
    long CallsToday,
    long CallsLastMinute,
    long CallsLastHour,
    long FailedToday,
    DateTimeOffset? LastCalledAtUtc,
    int DailyLimit,
    int MinuteLimit,
    int? RemainingToday,
    int? RemainingLastMinute,
    IReadOnlyList<TokenApiUsageDto> ApiBreakdown);

public sealed record TokenApiUsageDto(
    string ApiName,
    long TodayCalls,
    long FailedCalls,
    DateTimeOffset LastCalledAtUtc);

public sealed record TokenCallDto(
    long Id,
    string ApiName,
    string? Source,
    bool Success,
    int Rows,
    long DurationMs,
    DateTimeOffset CalledAtUtc,
    string? ErrorMessage);

public sealed record TokenCallPageDto(
    IReadOnlyList<TokenCallDto> Items,
    long Total,
    int Page,
    int PageSize);

public sealed record TokenCheckResultDto(string Status, string Message, DateTimeOffset CheckedAtUtc);
