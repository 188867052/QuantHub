IF OBJECT_ID(N'[dbo].[DataApiCallLogs]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[DataApiCallLogs] (
        [Id] bigint IDENTITY(1,1) NOT NULL,
        [ApiKey] nvarchar(120) NOT NULL,
        [UserEmail] nvarchar(320) NULL,
        [ClientIp] nvarchar(64) NULL,
        [StatusCode] int NOT NULL DEFAULT 200,
        [Rows] int NOT NULL DEFAULT 0,
        [CalledAtUtc] datetimeoffset NOT NULL,
        [CalledAtUnixMs] bigint NOT NULL,
        CONSTRAINT [PK_DataApiCallLogs] PRIMARY KEY ([Id])
    );
END;

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[DataApiCallLogs]', N'U') AND [name] = N'IX_DataApiCallLogs_CalledAtUnixMs')
CREATE INDEX [IX_DataApiCallLogs_CalledAtUnixMs] ON [dbo].[DataApiCallLogs] ([CalledAtUnixMs]);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[DataApiCallLogs]', N'U') AND [name] = N'IX_DataApiCallLogs_UserEmail')
CREATE INDEX [IX_DataApiCallLogs_UserEmail] ON [dbo].[DataApiCallLogs] ([UserEmail]);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[DataApiCallLogs]', N'U') AND [name] = N'IX_DataApiCallLogs_ApiKey')
CREATE INDEX [IX_DataApiCallLogs_ApiKey] ON [dbo].[DataApiCallLogs] ([ApiKey]);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[DataApiCallLogs]', N'U') AND [name] = N'IX_DataApiCallLogs_UserEmail_CalledAtUnixMs')
CREATE INDEX [IX_DataApiCallLogs_UserEmail_CalledAtUnixMs] ON [dbo].[DataApiCallLogs] ([UserEmail], [CalledAtUnixMs]);
