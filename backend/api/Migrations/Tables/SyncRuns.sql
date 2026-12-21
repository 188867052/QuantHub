CREATE TABLE IF NOT EXISTS [SyncRuns] (
    [Id] INTEGER NOT NULL CONSTRAINT [PK_SyncRuns] PRIMARY KEY AUTOINCREMENT,
    [JobId] INTEGER NOT NULL,
    [StartedAtUtc] TEXT NOT NULL,
    [FinishedAtUtc] TEXT NULL,
    [Status] INTEGER NOT NULL,
    [TriggeredBy] INTEGER NOT NULL,
    [RowsAffected] INTEGER NOT NULL DEFAULT 0,
    [Attempt] INTEGER NOT NULL DEFAULT 0,
    [DurationMs] INTEGER NOT NULL DEFAULT 0,
    [ErrorMessage] TEXT NULL,
    CONSTRAINT [FK_SyncRuns_SyncJobs_JobId] FOREIGN KEY ([JobId]) REFERENCES [SyncJobs] ([Id]) ON DELETE CASCADE
);

CREATE INDEX IF NOT EXISTS [IX_SyncRuns_JobId_Id] ON [SyncRuns] ([JobId], [Id]);
CREATE INDEX IF NOT EXISTS [IX_SyncRuns_StartedAtUtc] ON [SyncRuns] ([StartedAtUtc]);
CREATE INDEX IF NOT EXISTS [IX_SyncRuns_JobId_Status] ON [SyncRuns] ([JobId], [Status]);
