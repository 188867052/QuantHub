namespace QuantFold.Api.Models;

public sealed class SyncJob
{
    public int Id { get; set; }
    public string JobKey { get; set; } = string.Empty;
    public string DisplayName { get; set; } = string.Empty;
    public string ApiName { get; set; } = string.Empty;
    public bool IsEnabled { get; set; }
    public string DailyRunAt { get; set; } = "02:00";
    public DateTime? NextRunAtUtc { get; set; }
    public string? LastStatus { get; set; }
    public DateTime? LastStartedAtUtc { get; set; }
    public DateTime? LastFinishedAtUtc { get; set; }
    public int? LastRowsAffected { get; set; }
    public string? LastErrorMessage { get; set; }

    // 数据监控页物化统计：由启动时与同步成功后写入，页面直接读取，避免逐表 MAX/PRAGMA 查询。
    public long? RowCount { get; set; }
    public int? ColumnCount { get; set; }
    public string? LatestDate { get; set; }
    public string? EarliestDate { get; set; }
    public DateTime? DataSyncedAtUtc { get; set; }

    public DateTime CreatedAtUtc { get; set; }
    public DateTime UpdatedAtUtc { get; set; }

    public List<SyncRun> Runs { get; set; } = new();
}
