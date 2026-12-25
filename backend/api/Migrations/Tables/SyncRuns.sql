IF OBJECT_ID(N'[dbo].[SyncRuns]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[SyncRuns] (
        [Id] bigint IDENTITY(1,1) NOT NULL,
        [JobId] int NOT NULL,
        [StartedAtUtc] datetime2 NOT NULL,
        [FinishedAtUtc] datetime2 NULL,
        [Status] nvarchar(450) NOT NULL,
        [TriggeredBy] nvarchar(max) NOT NULL,
        [RowsAffected] int NOT NULL DEFAULT 0,
        [Attempt] int NOT NULL DEFAULT 0,
        [DurationMs] bigint NOT NULL DEFAULT 0,
        [ErrorMessage] nvarchar(2000) NULL,
        CONSTRAINT [FK_SyncRuns_SyncJobs_JobId] FOREIGN KEY ([JobId]) REFERENCES [dbo].[SyncJobs] ([Id]) ON DELETE CASCADE,
        CONSTRAINT [PK_SyncRuns] PRIMARY KEY ([Id])
    );
END;

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[SyncRuns]', N'U') AND [name] = N'IX_SyncRuns_JobId_Id')
CREATE INDEX [IX_SyncRuns_JobId_Id] ON [dbo].[SyncRuns] ([JobId], [Id]);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[SyncRuns]', N'U') AND [name] = N'IX_SyncRuns_StartedAtUtc')
CREATE INDEX [IX_SyncRuns_StartedAtUtc] ON [dbo].[SyncRuns] ([StartedAtUtc]);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[SyncRuns]', N'U') AND [name] = N'IX_SyncRuns_JobId_Status')
CREATE INDEX [IX_SyncRuns_JobId_Status] ON [dbo].[SyncRuns] ([JobId], [Status]);
