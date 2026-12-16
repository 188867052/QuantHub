IF OBJECT_ID(N'[dbo].[SyncRunLogs]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[SyncRunLogs] (
        [Id] bigint IDENTITY(1,1) NOT NULL,
        [RunId] bigint NOT NULL,
        [Level] nvarchar(8) NOT NULL,
        [Message] nvarchar(4000) NOT NULL,
        [CreatedAtUtc] datetime2 NOT NULL,
        CONSTRAINT [PK_SyncRunLogs] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_SyncRunLogs_SyncRuns_RunId]
            FOREIGN KEY ([RunId]) REFERENCES [dbo].[SyncRuns] ([Id]) ON DELETE CASCADE
    );
END;

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [name] = N'IX_SyncRunLogs_RunId_Id' AND [object_id] = OBJECT_ID(N'[dbo].[SyncRunLogs]'))
    CREATE INDEX [IX_SyncRunLogs_RunId_Id] ON [dbo].[SyncRunLogs] ([RunId], [Id]);
