IF OBJECT_ID(N'[dbo].[lixinger_cn_nolimit_shareholders]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[lixinger_cn_nolimit_shareholders] (
        [RowKey] nvarchar(450) NOT NULL,
        [StockCode] nvarchar(450) NULL,
        [DataDate] nvarchar(450) NULL,
        [declarationDate] nvarchar(max) NULL,
        [date] nvarchar(max) NULL,
        [name] nvarchar(max) NULL,
        [shareholderCategory] nvarchar(max) NULL,
        [holdings] bigint NULL,
        [property] nvarchar(max) NULL,
        [properties] nvarchar(max) NULL,
        [shareholderCategories] nvarchar(max) NULL,
        [outstandingSharesA] bigint NULL,
        [proportionOfOutstandingSharesA] float NULL,
        [PayloadJson] nvarchar(max) NOT NULL DEFAULT N'{}',
        [SyncedAtUtc] nvarchar(max) NOT NULL,
        CONSTRAINT [PK_lixinger_cn_nolimit_shareholders] PRIMARY KEY ([RowKey])
    );
END;

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[lixinger_cn_nolimit_shareholders]', N'U') AND [name] = N'IX_lixinger_cn_nolimit_shareholders_StockCode')
CREATE INDEX [IX_lixinger_cn_nolimit_shareholders_StockCode] ON [dbo].[lixinger_cn_nolimit_shareholders] ([StockCode]);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[lixinger_cn_nolimit_shareholders]', N'U') AND [name] = N'IX_lixinger_cn_nolimit_shareholders_DataDate')
CREATE INDEX [IX_lixinger_cn_nolimit_shareholders_DataDate] ON [dbo].[lixinger_cn_nolimit_shareholders] ([DataDate]);
