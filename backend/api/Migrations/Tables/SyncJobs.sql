CREATE TABLE IF NOT EXISTS [SyncJobs] (
    [Id] INTEGER NOT NULL CONSTRAINT [PK_SyncJobs] PRIMARY KEY AUTOINCREMENT,
    [JobKey] TEXT NOT NULL,
    [DisplayName] TEXT NOT NULL,
    [ApiName] TEXT NOT NULL,
    [IsEnabled] INTEGER NOT NULL DEFAULT 0,
    [DailyRunAt] TEXT NOT NULL DEFAULT '02:00',
    [NextRunAtUtc] TEXT NULL,
    [LastStatus] TEXT NULL,
    [LastStartedAtUtc] TEXT NULL,
    [LastFinishedAtUtc] TEXT NULL,
    [LastRowsAffected] INTEGER NULL,
    [LastErrorMessage] TEXT NULL,
    [CreatedAtUtc] TEXT NOT NULL,
    [UpdatedAtUtc] TEXT NOT NULL,
    -- 数据监控页物化统计字段（历史版本由 once 脚本补列，新库直接建在基表里）。
    [RowCount] INTEGER NULL,
    [ColumnCount] INTEGER NULL,
    [LatestDate] TEXT NULL,
    [DataSyncedAtUtc] TEXT NULL,
    [EarliestDate] TEXT NULL
);

CREATE UNIQUE INDEX IF NOT EXISTS [IX_SyncJobs_JobKey] ON [SyncJobs] ([JobKey]);

