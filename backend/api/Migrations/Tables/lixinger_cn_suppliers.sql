IF OBJECT_ID(N'[dbo].[lixinger_cn_suppliers]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[lixinger_cn_suppliers] (
        [RowKey] nvarchar(450) NOT NULL,
        [StockCode] nvarchar(450) NULL,
        [DataDate] nvarchar(450) NULL,
        [date] nvarchar(max) NULL,
        [declarationDate] nvarchar(max) NULL,
        [dataList] nvarchar(max) NULL,
        [top5Supplier] nvarchar(max) NULL,
        [PayloadJson] nvarchar(max) NOT NULL DEFAULT N'{}',
        [SyncedAtUtc] nvarchar(max) NOT NULL,
        CONSTRAINT [PK_lixinger_cn_suppliers] PRIMARY KEY ([RowKey])
    );
END;

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[lixinger_cn_suppliers]', N'U') AND [name] = N'IX_lixinger_cn_suppliers_StockCode')
CREATE INDEX [IX_lixinger_cn_suppliers_StockCode] ON [dbo].[lixinger_cn_suppliers] ([StockCode]);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[lixinger_cn_suppliers]', N'U') AND [name] = N'IX_lixinger_cn_suppliers_DataDate')
CREATE INDEX [IX_lixinger_cn_suppliers_DataDate] ON [dbo].[lixinger_cn_suppliers] ([DataDate]);
