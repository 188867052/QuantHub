namespace QuantFold.Api.Models;

/// <summary>A single HTTP API call recorded by the API logging middleware.</summary>
public sealed class ApiLog
{
    public long Id { get; set; }
    public DateTimeOffset RequestedAtUtc { get; set; }
    /// <summary>UTC Unix milliseconds; used for range queries because SQLite cannot compare DateTimeOffset columns.</summary>
    public long RequestedAtUnixMs { get; set; }
    public required string Method { get; set; }
    public required string Path { get; set; }
    public string? QueryString { get; set; }
    public string? RouteTemplate { get; set; }
    public int StatusCode { get; set; }
    public long DurationMs { get; set; }
    public bool Succeeded { get; set; }
    public int? UserId { get; set; }
    public string? UserEmail { get; set; }
    public string? ClientIp { get; set; }
    public string? UserAgent { get; set; }
    public string? RequestBody { get; set; }
    public string? ErrorMessage { get; set; }
}
