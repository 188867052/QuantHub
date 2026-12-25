IF OBJECT_ID(N'[dbo].[lixinger_cn_profile]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[lixinger_cn_profile] (
        [RowKey] nvarchar(450) NOT NULL,
        [StockCode] nvarchar(450) NULL,
        [DataDate] nvarchar(450) NULL,
        [city] nvarchar(max) NULL,
        [province] nvarchar(max) NULL,
        [companyName] nvarchar(max) NULL,
        [historyStockNames] nvarchar(max) NULL,
        [actualControllerTypes] nvarchar(max) NULL,
        [actualControllerName] nvarchar(max) NULL,
        [PayloadJson] nvarchar(max) NOT NULL DEFAULT N'{}',
        [SyncedAtUtc] nvarchar(max) NOT NULL,
        CONSTRAINT [PK_lixinger_cn_profile] PRIMARY KEY ([RowKey])
    );
END;

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[lixinger_cn_profile]', N'U') AND [name] = N'IX_lixinger_cn_profile_StockCode')
CREATE INDEX [IX_lixinger_cn_profile_StockCode] ON [dbo].[lixinger_cn_profile] ([StockCode]);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[lixinger_cn_profile]', N'U') AND [name] = N'IX_lixinger_cn_profile_DataDate')
CREATE INDEX [IX_lixinger_cn_profile_DataDate] ON [dbo].[lixinger_cn_profile] ([DataDate]);
