IF OBJECT_ID(N'[dbo].[ApiLogs]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[ApiLogs] (
        [Id] bigint IDENTITY(1,1) NOT NULL,
        [RequestedAtUtc] datetimeoffset NOT NULL,
        [Method] nvarchar(12) NOT NULL,
        [Path] nvarchar(450) NOT NULL,
        [QueryString] nvarchar(1000) NULL,
        [RouteTemplate] nvarchar(500) NULL,
        [StatusCode] int NOT NULL,
        [DurationMs] bigint NOT NULL DEFAULT 0,
        [Succeeded] bit NOT NULL DEFAULT 1,
        [UserId] int NULL,
        [UserEmail] nvarchar(320) NULL,
        [ClientIp] nvarchar(64) NULL,
        [UserAgent] nvarchar(500) NULL,
        [RequestBody] nvarchar(4000) NULL,
        [ErrorMessage] nvarchar(2000) NULL,
        [RequestedAtUnixMs] bigint NOT NULL DEFAULT 0,
        CONSTRAINT [PK_ApiLogs] PRIMARY KEY ([Id])
    );
END;

-- 历史遗留索引：线上库已存在，保留定义以免全新库与线上结构不一致。
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[ApiLogs]', N'U') AND [name] = N'IX_ApiLogs_RequestedAtUtc')
CREATE INDEX [IX_ApiLogs_RequestedAtUtc] ON [dbo].[ApiLogs] ([RequestedAtUtc]);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[ApiLogs]', N'U') AND [name] = N'IX_ApiLogs_StatusCode')
CREATE INDEX [IX_ApiLogs_StatusCode] ON [dbo].[ApiLogs] ([StatusCode]);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[ApiLogs]', N'U') AND [name] = N'IX_ApiLogs_Path')
CREATE INDEX [IX_ApiLogs_Path] ON [dbo].[ApiLogs] ([Path]);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[ApiLogs]', N'U') AND [name] = N'IX_ApiLogs_UserEmail')
CREATE INDEX [IX_ApiLogs_UserEmail] ON [dbo].[ApiLogs] ([UserEmail]);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[ApiLogs]', N'U') AND [name] = N'IX_ApiLogs_RequestedAtUnixMs')
CREATE INDEX [IX_ApiLogs_RequestedAtUnixMs] ON [dbo].[ApiLogs] ([RequestedAtUnixMs]);
