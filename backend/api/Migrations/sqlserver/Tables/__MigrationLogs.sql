IF OBJECT_ID(N'[dbo].[__MigrationLogs]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[__MigrationLogs] (
        [Id] bigint IDENTITY(1,1) NOT NULL CONSTRAINT [PK___MigrationLogs] PRIMARY KEY,
        [BatchId] nvarchar(32) NOT NULL CONSTRAINT [DF___MigrationLogs_BatchId] DEFAULT N'',
        [ScriptType] nvarchar(16) NOT NULL,
        [Name] nvarchar(512) NOT NULL,
        [Checksum] char(64) NOT NULL,
        [Status] nvarchar(16) NOT NULL,
        [DurationMs] bigint NOT NULL CONSTRAINT [DF___MigrationLogs_DurationMs] DEFAULT 0,
        [Message] nvarchar(max) NOT NULL CONSTRAINT [DF___MigrationLogs_Message] DEFAULT N'',
        [AppliedAt] datetime2 NOT NULL
    );
END;

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [name] = N'IX___MigrationLogs_Once' AND [object_id] = OBJECT_ID(N'[dbo].[__MigrationLogs]'))
    CREATE UNIQUE INDEX [IX___MigrationLogs_Once]
        ON [dbo].[__MigrationLogs] ([Name])
        WHERE [ScriptType] = N'Once' AND [Status] = N'Applied';
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [name] = N'IX___MigrationLogs_Batch' AND [object_id] = OBJECT_ID(N'[dbo].[__MigrationLogs]'))
    CREATE INDEX [IX___MigrationLogs_Batch] ON [dbo].[__MigrationLogs] ([BatchId]);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [name] = N'IX___MigrationLogs_Type_Status' AND [object_id] = OBJECT_ID(N'[dbo].[__MigrationLogs]'))
    CREATE INDEX [IX___MigrationLogs_Type_Status] ON [dbo].[__MigrationLogs] ([ScriptType], [Status]);
