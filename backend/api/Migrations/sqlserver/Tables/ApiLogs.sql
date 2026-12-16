IF OBJECT_ID(N'[dbo].[ApiLogs]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[ApiLogs] (
        [Id] bigint IDENTITY(1,1) NOT NULL,
        [RequestedAtUtc] datetimeoffset NOT NULL,
        [Method] nvarchar(12) NOT NULL,
        [Path] nvarchar(500) NOT NULL,
        [QueryString] nvarchar(1000) NULL,
        [RouteTemplate] nvarchar(500) NULL,
        [StatusCode] int NOT NULL,
        [DurationMs] bigint NOT NULL CONSTRAINT [DF_ApiLogs_DurationMs] DEFAULT 0,
        [Succeeded] bit NOT NULL CONSTRAINT [DF_ApiLogs_Succeeded] DEFAULT 1,
        [UserId] int NULL,
        [UserEmail] nvarchar(320) NULL,
        [ClientIp] nvarchar(64) NULL,
        [UserAgent] nvarchar(500) NULL,
        [RequestBody] nvarchar(4000) NULL,
        [ErrorMessage] nvarchar(2000) NULL,
        CONSTRAINT [PK_ApiLogs] PRIMARY KEY ([Id])
    );
END;

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [name] = N'IX_ApiLogs_StatusCode' AND [object_id] = OBJECT_ID(N'[dbo].[ApiLogs]'))
    CREATE INDEX [IX_ApiLogs_StatusCode] ON [dbo].[ApiLogs] ([StatusCode]);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [name] = N'IX_ApiLogs_Path' AND [object_id] = OBJECT_ID(N'[dbo].[ApiLogs]'))
    CREATE INDEX [IX_ApiLogs_Path] ON [dbo].[ApiLogs] ([Path]);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [name] = N'IX_ApiLogs_UserEmail' AND [object_id] = OBJECT_ID(N'[dbo].[ApiLogs]'))
    CREATE INDEX [IX_ApiLogs_UserEmail] ON [dbo].[ApiLogs] ([UserEmail]);
