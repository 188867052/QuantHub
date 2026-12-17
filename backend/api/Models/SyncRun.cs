namespace QuantFold.Api.Models;

public sealed class SyncRun
{
    public long Id { get; set; }
    public int JobId { get; set; }
    public SyncJob? Job { get; set; }
    public DateTime StartedAtUtc { get; set; }
    public DateTime? FinishedAtUtc { get; set; }
    public SyncRunStatus Status { get; set; }
    public SyncTriggerKind TriggeredBy { get; set; }
    public int RowsAffected { get; set; }
    public int Attempt { get; set; }
    public long DurationMs { get; set; }
    public string? ErrorMessage { get; set; }

    public List<SyncRunLog> Logs { get; set; } = new();
}
