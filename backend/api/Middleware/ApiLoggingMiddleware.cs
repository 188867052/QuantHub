using System.Diagnostics;
using System.Security.Claims;
using System.Text;
using System.Text.RegularExpressions;
using Microsoft.AspNetCore.Mvc.Controllers;
using QuantFold.Api.Data;
using QuantFold.Api.Models;

namespace QuantFold.Api.Middleware;

/// <summary>
/// Records every /api request into [ApiLogs]. Logging is best-effort: a failure to
/// persist a log entry must never change the outcome of the originating request.
/// </summary>
public sealed class ApiLoggingMiddleware(
    RequestDelegate next,
    IServiceScopeFactory scopeFactory,
    ILogger<ApiLoggingMiddleware> logger)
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
            await PersistAsync(BuildLog(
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
            Method = Truncate(request.Method, 12) ?? string.Empty,
            Path = Truncate(request.Path.Value, 500) ?? string.Empty,
            QueryString = Truncate(request.QueryString.Value, 1000),
            RouteTemplate = descriptor?.AttributeRouteInfo?.Template is { } template
                ? Truncate(template.StartsWith('/') ? template : "/" + template, 500)
                : null,
            StatusCode = statusCode,
            DurationMs = durationMs,
            Succeeded = statusCode is >= 200 and < 400,
            UserId = int.TryParse(userIdValue, out var userId) ? userId : null,
            UserEmail = user.FindFirstValue(ClaimTypes.Email) is { } email ? Truncate(email, 320) : null,
            ClientIp = Truncate(clientIp, 64),
            UserAgent = Truncate(request.Headers.UserAgent.ToString(), 500),
            RequestBody = requestBody,
            ErrorMessage = Truncate(errorMessage, 2000)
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

    private async Task PersistAsync(ApiLog log)
    {
        try
        {
            await using var scope = scopeFactory.CreateAsyncScope();
            var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
            db.ApiLogs.Add(log);
            await db.SaveChangesAsync(CancellationToken.None);
        }
        catch (Exception exception)
        {
            logger.LogWarning(exception, "Could not record API log for {Method} {Path}.", log.Method, log.Path);
        }
    }

    private static string? Truncate(string? value, int maxLength)
        => string.IsNullOrEmpty(value) ? null : value.Length <= maxLength ? value : value[..maxLength];
}

public static class ApiLoggingMiddlewareExtensions
{
    public static IApplicationBuilder UseApiLogging(this IApplicationBuilder app)
        => app.UseMiddleware<ApiLoggingMiddleware>();
}
