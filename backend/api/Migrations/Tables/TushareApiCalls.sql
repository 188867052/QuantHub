IF OBJECT_ID(N'[dbo].[TushareApiCalls]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[TushareApiCalls] (
        [Id] bigint IDENTITY(1,1) NOT NULL,
        [ApiName] nvarchar(120) NOT NULL,
        [Source] nvarchar(120) NULL,
        [Success] bit NOT NULL DEFAULT 1,
        [Rows] int NOT NULL DEFAULT 0,
        [DurationMs] bigint NOT NULL DEFAULT 0,
        [CalledAtUtc] datetimeoffset NOT NULL,
        [CalledAtUnixMs] bigint NOT NULL,
        [ErrorMessage] nvarchar(2000) NULL,
        CONSTRAINT [PK_TushareApiCalls] PRIMARY KEY ([Id])
    );
END;

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[TushareApiCalls]', N'U') AND [name] = N'IX_TushareApiCalls_CalledAtUnixMs')
CREATE INDEX [IX_TushareApiCalls_CalledAtUnixMs] ON [dbo].[TushareApiCalls] ([CalledAtUnixMs]);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[TushareApiCalls]', N'U') AND [name] = N'IX_TushareApiCalls_ApiName')
CREATE INDEX [IX_TushareApiCalls_ApiName] ON [dbo].[TushareApiCalls] ([ApiName]);
