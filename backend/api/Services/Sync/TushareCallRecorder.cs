using Microsoft.EntityFrameworkCore;
using QuantFold.Api.Data;
using QuantFold.Api.Models;

namespace QuantFold.Api.Services.Sync;

/// <summary>
/// Persists one row per Tushare HTTP request so the admin console can show how much of
/// the provider's call quota is already used. Recording is best-effort: a failure here
/// must never break the sync job or the manual token check that triggered it.
/// </summary>
public sealed class TushareCallRecorder
{
    private static readonly AsyncLocal<string?> SourceHolder = new();

    private readonly IServiceScopeFactory _scopeFactory;
    private readonly ILogger<TushareCallRecorder> _logger;

    public TushareCallRecorder(IServiceScopeFactory scopeFactory, ILogger<TushareCallRecorder> logger)
    {
        _scopeFactory = scopeFactory;
        _logger = logger;
    }

    /// <summary>
    /// Ambient caller description picked up by <see cref="TushareClient"/>; set for the
    /// duration of a sync run so every page request is attributed to its job.
    /// </summary>
    public static string? CurrentSource
    {
        get => SourceHolder.Value;
        set => SourceHolder.Value = value;
    }

    public async Task RecordAsync(
        string apiName,
        bool success,
        int rows,
        long durationMs,
        string? errorMessage,
        string? source = null,
        CancellationToken cancellationToken = default)
    {
        try
        {
            await using var scope = _scopeFactory.CreateAsyncScope();
            var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
            var now = DateTimeOffset.UtcNow;
            db.TushareApiCalls.Add(new TushareApiCall
            {
                ApiName = Truncate(apiName, 120) ?? string.Empty,
                Source = Truncate(source ?? CurrentSource, 120),
                Success = success,
                Rows = rows,
                DurationMs = durationMs,
                CalledAtUtc = now,
                CalledAtUnixMs = now.ToUnixTimeMilliseconds(),
                ErrorMessage = Truncate(errorMessage, 2000)
            });
            await db.SaveChangesAsync(cancellationToken);
        }
        catch (Exception exception)
        {
            _logger.LogWarning(exception, "无法记录 Tushare 调用（{Api}）。", apiName);
        }
    }

    private static string? Truncate(string? value, int maxLength)
        => string.IsNullOrEmpty(value) ? null : (value.Length <= maxLength ? value : value[..maxLength]);
}
