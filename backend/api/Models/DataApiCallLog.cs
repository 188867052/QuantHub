namespace QuantFold.Api.Models;

/// <summary>
/// One call to the public data API shown on the /docs page
/// (GET /api/data/{key}/records). Only these calls are metered, so the admin console can
/// report per-customer usage and enforce a daily quota.
/// </summary>
public sealed class DataApiCallLog
{
    public long Id { get; set; }

    /// <summary>Dataset key from the docs catalog, e.g. bak_basic or daily.</summary>
    public required string ApiKey { get; set; }

    /// <summary>Signed-in customer email; null for anonymous callers.</summary>
    public string? UserEmail { get; set; }

    public string? ClientIp { get; set; }

    public int StatusCode { get; set; } = 200;

    /// <summary>Rows returned (0 for rejected or empty responses).</summary>
    public int Rows { get; set; }

    public DateTimeOffset CalledAtUtc { get; set; }

    public long CalledAtUnixMs { get; set; }
}

/// <summary>Per-customer daily call allowance for the public data API.</summary>
public sealed class DataApiQuota
{
    public required string UserEmail { get; set; }

    /// <summary>0 means unlimited.</summary>
    public int DailyLimit { get; set; }

    public DateTimeOffset UpdatedAtUtc { get; set; }
}
