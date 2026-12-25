IF OBJECT_ID(N'[dbo].[BaiduPanLinks]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[BaiduPanLinks] (
        [Id] int IDENTITY(1,1) NOT NULL,
        [Title] nvarchar(200) NOT NULL,
        [Category] nvarchar(64) NOT NULL DEFAULT N'未分类',
        [ShareUrl] nvarchar(1000) NOT NULL,
        [ExtractCode] nvarchar(16) NULL,
        [Description] nvarchar(1000) NULL,
        [FileSize] nvarchar(64) NULL,
        [IsEnabled] bit NOT NULL DEFAULT 1,
        [SortOrder] int NOT NULL DEFAULT 0,
        [ExpireAtUtc] datetimeoffset NULL,
        [Remark] nvarchar(1000) NULL,
        [CopyCount] bigint NOT NULL DEFAULT 0,
        [LastCopiedAtUtc] nvarchar(max) NULL,
        [CreatedAtUtc] datetimeoffset NOT NULL,
        [UpdatedAtUtc] datetimeoffset NOT NULL,
        [CreatedByEmail] nvarchar(320) NULL,
        [VisitLimit] int NOT NULL DEFAULT 0,
        [VisitCount] int NOT NULL DEFAULT 0,
        [LastVisitedAtUtc] datetimeoffset NULL,
        [IsInvalid] bit NOT NULL DEFAULT 0,
        [CheckStatus] nvarchar(16) NULL,
        [CheckMessage] nvarchar(500) NULL,
        [CheckHttpStatus] int NULL,
        [LastCheckedAtUtc] datetimeoffset NULL,
        [OfferId] nvarchar(64) NULL,
        [CoverageStartYear] int NULL,
        [CoverageStartMonth] int NULL,
        [CoverageEndYear] int NULL,
        [CoverageEndMonth] int NULL,
        CONSTRAINT [PK_BaiduPanLinks] PRIMARY KEY ([Id])
    );
END;

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[BaiduPanLinks]', N'U') AND [name] = N'IX_BaiduPanLinks_Enabled_Sort')
CREATE INDEX [IX_BaiduPanLinks_Enabled_Sort] ON [dbo].[BaiduPanLinks] ([IsEnabled], [SortOrder], [Id]);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[BaiduPanLinks]', N'U') AND [name] = N'IX_BaiduPanLinks_Category')
CREATE INDEX [IX_BaiduPanLinks_Category] ON [dbo].[BaiduPanLinks] ([Category]);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[BaiduPanLinks]', N'U') AND [name] = N'IX_BaiduPanLinks_UpdatedAtUtc')
CREATE INDEX [IX_BaiduPanLinks_UpdatedAtUtc] ON [dbo].[BaiduPanLinks] ([UpdatedAtUtc]);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[BaiduPanLinks]', N'U') AND [name] = N'IX_BaiduPanLinks_OfferId')
CREATE INDEX [IX_BaiduPanLinks_OfferId] ON [dbo].[BaiduPanLinks] ([OfferId]);
