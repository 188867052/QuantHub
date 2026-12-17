namespace QuantFold.Api.Models;

public enum SyncRunStatus
{
    Running = 0,
    Success = 1,
    Failed = 2
}

public enum SyncTriggerKind
{
    Scheduled = 0,
    Manual = 1
}
