using System.Diagnostics;
using System.Security.Claims;
using System.Text;
using System.Text.RegularExpressions;
using Microsoft.AspNetCore.Mvc.Controllers;
using QuantFold.Api.Infrastructure;
using QuantFold.Api.Models;
using QuantFold.Api.Monitoring;
using QuantFold.Api.Security;

namespace QuantFold.Api.Middleware;

/// <summary>
/// Records every /api request into [ApiLogs]. Logging is best-effort: a failure to
/// persist a log entry must never change the outcome of the originating request.
/// </summary>
public sealed class ApiLoggingMiddleware(
    RequestDelegate next,
    ApiLogWriter logWriter)
{
    private const int MaxBodyLength = 2000;
    private const long MaxBodyBytes = 64 * 1024;

    // Passwords, tokens and secrets are replaced before the request body is stored.
    private static readonly Regex SensitiveValuePattern = new(
        "\"(?:password|currentpassword|newpassword|confirmpassword|token|accesstoken|refreshtoken|secret|apikey|jwt)\"\\s*:\\s*\"(?:\\\\.|[^\"\\\\])*\"",
        RegexOptions.IgnoreCase | RegexOptions.Compiled | RegexOptions.CultureInvariant);

    public async Task InvokeAsync(HttpContext context)
    {
        if (!context.Request.Path.StartsWithSegments("/api"))
        {
            await next(context);
            return;
        }

        // 一键测试页的探测请求：不写 ApiLog，避免几百个并发探测污染性能统计并产生 SQLite 写锁竞争。
        // 判定必须是服务端可验证的（内部 token / 本机来源 / 管理员会话），见 ProbeRequest。
        if (ProbeRequest.IsProbe(context))
        {
            await next(context);
            return;
        }

        var startedAt = DateTimeOffset.UtcNow;
        var stopwatch = Stopwatch.StartNew();
        var requestBody = await ReadBodyAsync(context);
        var statusCode = 500;
        string? errorMessage = null;
        try
        {
            await next(context);
            statusCode = context.Response.StatusCode;
        }
        catch (Exception exception)
        {
            errorMessage = exception.Message;
            throw;
        }
        finally
        {
            stopwatch.Stop();
            // 日志是 best-effort：入队即返回，SQLite 写入由后台批量完成，不增加接口延迟。
            logWriter.TryEnqueue(BuildLog(
                context, startedAt, statusCode, stopwatch.ElapsedMilliseconds, requestBody, errorMessage));
        }
    }

    private static ApiLog BuildLog(
        HttpContext context,
        DateTimeOffset startedAt,
        int statusCode,
        long durationMs,
        string? requestBody,
        string? errorMessage)
    {
        var request = context.Request;
        var user = context.User;
        // Align the display timestamp with the indexed millisecond column so that
        // "sort by time" is exact even for calls landing in the same millisecond.
        var requestedAtMs = startedAt.ToUnixTimeMilliseconds();
        var userIdValue = user.FindFirstValue(ClaimTypes.NameIdentifier);
        var descriptor = context.GetEndpoint()?.Metadata.GetMetadata<ControllerActionDescriptor>();
        var forwarded = request.Headers["X-Forwarded-For"].ToString();
        var clientIp = forwarded.Split(',', StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries)
            .FirstOrDefault() ?? context.Connection.RemoteIpAddress?.ToString();

        return new ApiLog
        {
            RequestedAtUtc = DateTimeOffset.FromUnixTimeMilliseconds(requestedAtMs),
            RequestedAtUnixMs = requestedAtMs,
            Method = request.Method.Truncate(12) ?? string.Empty,
            Path = request.Path.Value.Truncate(500) ?? string.Empty,
            QueryString = request.QueryString.Value.Truncate(1000),
            RouteTemplate = descriptor?.AttributeRouteInfo?.Template is { } template
                ? (template.StartsWith('/') ? template : "/" + template).Truncate(500)
                : null,
            StatusCode = statusCode,
            DurationMs = durationMs,
            Succeeded = statusCode is >= 200 and < 400,
            UserId = int.TryParse(userIdValue, out var userId) ? userId : null,
            UserEmail = user.FindFirstValue(ClaimTypes.Email) is { } email ? email.Truncate(320) : null,
            ClientIp = clientIp.Truncate(64),
            UserAgent = request.Headers.UserAgent.ToString().Truncate(500),
            RequestBody = requestBody,
            ErrorMessage = errorMessage.Truncate(2000)
        };
    }

    private static async Task<string?> ReadBodyAsync(HttpContext context)
    {
        var request = context.Request;
        if (request.ContentLength is null or <= 0 or > MaxBodyBytes)
            return null;
        if (!(request.ContentType?.Contains("json", StringComparison.OrdinalIgnoreCase) ?? false))
            return null;

        try
        {
            request.EnableBuffering();
            using var reader = new StreamReader(
                request.Body, Encoding.UTF8, detectEncodingFromByteOrderMarks: false, leaveOpen: true);
            var body = await reader.ReadToEndAsync(CancellationToken.None);
            var sanitized = SensitiveValuePattern.Replace(body, match =>
            {
                var colon = match.Value.IndexOf(':');
                return colon < 0 ? "\"***\"" : match.Value[..(colon + 1)] + " \"***\"";
            });
            return sanitized.Length > MaxBodyLength ? sanitized[..MaxBodyLength] + "…" : sanitized;
        }
        catch
        {
            return null;
        }
        finally
        {
            try { request.Body.Position = 0; } catch { /* body already consumed */ }
        }
    }
}

public static class ApiLoggingMiddlewareExtensions
{
    public static IApplicationBuilder UseApiLogging(this IApplicationBuilder app)
        => app.UseMiddleware<ApiLoggingMiddleware>();
}
