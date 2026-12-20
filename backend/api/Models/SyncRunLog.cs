namespace QuantFold.Api.Models;

public sealed class SyncRunLog
{
    public long Id { get; set; }
    public long RunId { get; set; }
    public SyncRun? Run { get; set; }
    public SyncLogLevel Level { get; set; } = SyncLogLevel.INFO;
    public string Message { get; set; } = string.Empty;
    public DateTime CreatedAtUtc { get; set; }
}
