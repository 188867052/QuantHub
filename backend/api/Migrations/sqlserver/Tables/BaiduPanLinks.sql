-- 百度网盘分享链接（SQL Server 版本）
IF OBJECT_ID(N'[dbo].[BaiduPanLinks]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[BaiduPanLinks] (
        [Id] int IDENTITY(1,1) NOT NULL,
        [Title] nvarchar(200) NOT NULL,
        [Category] nvarchar(64) NOT NULL CONSTRAINT [DF_BaiduPanLinks_Category] DEFAULT N'未分类',
        [ShareUrl] nvarchar(1000) NOT NULL,
        [ExtractCode] nvarchar(16) NULL,
        [Description] nvarchar(1000) NULL,
        [FileSize] nvarchar(64) NULL,
        [IsEnabled] bit NOT NULL CONSTRAINT [DF_BaiduPanLinks_IsEnabled] DEFAULT 1,
        [SortOrder] int NOT NULL CONSTRAINT [DF_BaiduPanLinks_SortOrder] DEFAULT 0,
        [ExpireAtUtc] datetimeoffset NULL,
        [Remark] nvarchar(1000) NULL,
        [CopyCount] int NOT NULL CONSTRAINT [DF_BaiduPanLinks_CopyCount] DEFAULT 0,
        [LastCopiedAtUtc] datetimeoffset NULL,
        [CreatedAtUtc] datetimeoffset NOT NULL,
        [UpdatedAtUtc] datetimeoffset NOT NULL,
        [CreatedByEmail] nvarchar(320) NULL,
        CONSTRAINT [PK_BaiduPanLinks] PRIMARY KEY ([Id])
    );
END;

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [name] = N'IX_BaiduPanLinks_Enabled_Sort' AND [object_id] = OBJECT_ID(N'[dbo].[BaiduPanLinks]'))
    CREATE INDEX [IX_BaiduPanLinks_Enabled_Sort] ON [dbo].[BaiduPanLinks] ([IsEnabled], [SortOrder], [Id]);

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [name] = N'IX_BaiduPanLinks_Category' AND [object_id] = OBJECT_ID(N'[dbo].[BaiduPanLinks]'))
    CREATE INDEX [IX_BaiduPanLinks_Category] ON [dbo].[BaiduPanLinks] ([Category]);

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [name] = N'IX_BaiduPanLinks_UpdatedAtUtc' AND [object_id] = OBJECT_ID(N'[dbo].[BaiduPanLinks]'))
    CREATE INDEX [IX_BaiduPanLinks_UpdatedAtUtc] ON [dbo].[BaiduPanLinks] ([UpdatedAtUtc]);
