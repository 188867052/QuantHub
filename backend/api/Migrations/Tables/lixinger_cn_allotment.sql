IF OBJECT_ID(N'[dbo].[lixinger_cn_allotment]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[lixinger_cn_allotment] (
        [RowKey] nvarchar(450) NOT NULL,
        [StockCode] nvarchar(450) NULL,
        [DataDate] nvarchar(450) NULL,
        [date] nvarchar(max) NULL,
        [allotmentPrice] float NULL,
        [allotmentRatio] float NULL,
        [declarationDate] nvarchar(max) NULL,
        [PayloadJson] nvarchar(max) NOT NULL DEFAULT N'{}',
        [SyncedAtUtc] nvarchar(max) NOT NULL,
        CONSTRAINT [PK_lixinger_cn_allotment] PRIMARY KEY ([RowKey])
    );
END;

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[lixinger_cn_allotment]', N'U') AND [name] = N'IX_lixinger_cn_allotment_StockCode')
CREATE INDEX [IX_lixinger_cn_allotment_StockCode] ON [dbo].[lixinger_cn_allotment] ([StockCode]);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[lixinger_cn_allotment]', N'U') AND [name] = N'IX_lixinger_cn_allotment_DataDate')
CREATE INDEX [IX_lixinger_cn_allotment_DataDate] ON [dbo].[lixinger_cn_allotment] ([DataDate]);
