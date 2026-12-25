IF OBJECT_ID(N'[dbo].[lixinger_cn_fund_collection_shareholders]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[lixinger_cn_fund_collection_shareholders] (
        [RowKey] nvarchar(450) NOT NULL,
        [StockCode] nvarchar(450) NULL,
        [DataDate] nvarchar(450) NULL,
        [date] nvarchar(max) NULL,
        [marketCap] bigint NULL,
        [holdings] bigint NULL,
        [name] nvarchar(max) NULL,
        [fundCollectionCode] nvarchar(max) NULL,
        [outstandingSharesA] bigint NULL,
        [proportionOfOutstandingSharesA] float NULL,
        [PayloadJson] nvarchar(max) NOT NULL DEFAULT N'{}',
        [SyncedAtUtc] nvarchar(max) NOT NULL,
        CONSTRAINT [PK_lixinger_cn_fund_collection_shareholders] PRIMARY KEY ([RowKey])
    );
END;

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[lixinger_cn_fund_collection_shareholders]', N'U') AND [name] = N'IX_lixinger_cn_fund_collection_shareholders_StockCode')
CREATE INDEX [IX_lixinger_cn_fund_collection_shareholders_StockCode] ON [dbo].[lixinger_cn_fund_collection_shareholders] ([StockCode]);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[lixinger_cn_fund_collection_shareholders]', N'U') AND [name] = N'IX_lixinger_cn_fund_collection_shareholders_DataDate')
CREATE INDEX [IX_lixinger_cn_fund_collection_shareholders_DataDate] ON [dbo].[lixinger_cn_fund_collection_shareholders] ([DataDate]);
