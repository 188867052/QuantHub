IF OBJECT_ID(N'[dbo].[SyncJobs]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[SyncJobs] (
        [Id] int IDENTITY(1,1) NOT NULL,
        [JobKey] nvarchar(120) NOT NULL,
        [DisplayName] nvarchar(120) NOT NULL,
        [ApiName] nvarchar(120) NOT NULL,
        [IsEnabled] bit NOT NULL DEFAULT 0,
        [DailyRunAt] nvarchar(8) NOT NULL DEFAULT N'02:00',
        [NextRunAtUtc] datetime2 NULL,
        [LastStatus] nvarchar(16) NULL,
        [LastStartedAtUtc] datetime2 NULL,
        [LastFinishedAtUtc] datetime2 NULL,
        [LastRowsAffected] int NULL,
        [LastErrorMessage] nvarchar(2000) NULL,
        [CreatedAtUtc] datetime2 NOT NULL,
        [UpdatedAtUtc] datetime2 NOT NULL,
        [RowCount] bigint NULL,
        [ColumnCount] int NULL,
        [LatestDate] nvarchar(max) NULL,
        [DataSyncedAtUtc] datetime2 NULL,
        [EarliestDate] nvarchar(max) NULL,
        CONSTRAINT [PK_SyncJobs] PRIMARY KEY ([Id])
    );
END;

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[SyncJobs]', N'U') AND [name] = N'IX_SyncJobs_JobKey')
CREATE UNIQUE INDEX [IX_SyncJobs_JobKey] ON [dbo].[SyncJobs] ([JobKey]);
