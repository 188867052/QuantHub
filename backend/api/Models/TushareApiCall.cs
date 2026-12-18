namespace QuantFold.Api.Models;

/// <summary>
/// One outbound Tushare HTTP request. Tushare enforces per-minute / per-day call quotas,
/// so every request (including retries and manual token checks) is recorded here and the
/// Token 管理 page reports the consumption against the configured limits.
/// </summary>
public sealed class TushareApiCall
{
    public long Id { get; set; }

    /// <summary>Tushare API name, e.g. trade_cal or daily.</summary>
    public required string ApiName { get; set; }

    /// <summary>Caller: sync job key, "token-check", or null for ad-hoc calls.</summary>
    public string? Source { get; set; }

    public bool Success { get; set; } = true;

    /// <summary>Rows returned by this single HTTP request.</summary>
    public int Rows { get; set; }

    public long DurationMs { get; set; }

    public DateTimeOffset CalledAtUtc { get; set; }

    /// <summary>Indexed millisecond timestamp used for fast quota windows.</summary>
    public long CalledAtUnixMs { get; set; }

    public string? ErrorMessage { get; set; }
}
