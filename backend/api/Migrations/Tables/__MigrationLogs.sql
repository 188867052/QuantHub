IF OBJECT_ID(N'[dbo].[__MigrationLogs]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[__MigrationLogs] (
        [Id] bigint IDENTITY(1,1),
        [BatchId] nvarchar(450) NOT NULL DEFAULT N'',
        [ScriptType] nvarchar(450) NOT NULL,
        [Name] nvarchar(450) NOT NULL,
        [Checksum] nvarchar(max) NOT NULL,
        [Status] nvarchar(450) NOT NULL,
        [DurationMs] bigint NOT NULL DEFAULT 0,
        [Message] nvarchar(max) NOT NULL DEFAULT N'',
        [AppliedAt] nvarchar(max) NOT NULL,
        CONSTRAINT [PK___MigrationLogs] PRIMARY KEY ([Id])
    );
END;

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[__MigrationLogs]', N'U') AND [name] = N'IX___MigrationLogs_Once')
CREATE UNIQUE INDEX [IX___MigrationLogs_Once] ON [dbo].[__MigrationLogs] ([Name])
    WHERE [ScriptType] = N'Once' AND [Status] = N'Applied';
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[__MigrationLogs]', N'U') AND [name] = N'IX___MigrationLogs_Batch')
CREATE INDEX [IX___MigrationLogs_Batch] ON [dbo].[__MigrationLogs] ([BatchId]);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[__MigrationLogs]', N'U') AND [name] = N'IX___MigrationLogs_Type_Status')
CREATE INDEX [IX___MigrationLogs_Type_Status] ON [dbo].[__MigrationLogs] ([ScriptType], [Status]);
