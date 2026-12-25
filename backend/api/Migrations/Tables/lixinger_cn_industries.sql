IF OBJECT_ID(N'[dbo].[lixinger_cn_industries]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[lixinger_cn_industries] (
        [RowKey] nvarchar(450) NOT NULL,
        [StockCode] nvarchar(450) NULL,
        [DataDate] nvarchar(450) NULL,
        [areaCode] nvarchar(max) NULL,
        [source] nvarchar(max) NULL,
        [name] nvarchar(max) NULL,
        [PayloadJson] nvarchar(max) NOT NULL DEFAULT N'{}',
        [SyncedAtUtc] nvarchar(max) NOT NULL,
        CONSTRAINT [PK_lixinger_cn_industries] PRIMARY KEY ([RowKey])
    );
END;

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[lixinger_cn_industries]', N'U') AND [name] = N'IX_lixinger_cn_industries_StockCode')
CREATE INDEX [IX_lixinger_cn_industries_StockCode] ON [dbo].[lixinger_cn_industries] ([StockCode]);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[lixinger_cn_industries]', N'U') AND [name] = N'IX_lixinger_cn_industries_DataDate')
CREATE INDEX [IX_lixinger_cn_industries_DataDate] ON [dbo].[lixinger_cn_industries] ([DataDate]);
