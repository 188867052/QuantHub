IF OBJECT_ID(N'[dbo].[lixinger_cn_operating_data]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[lixinger_cn_operating_data] (
        [RowKey] nvarchar(450) NOT NULL,
        [StockCode] nvarchar(450) NULL,
        [DataDate] nvarchar(450) NULL,
        [date] nvarchar(max) NULL,
        [declarationDate] nvarchar(max) NULL,
        [dataList] nvarchar(max) NULL,
        [startDate] nvarchar(max) NULL,
        [PayloadJson] nvarchar(max) NOT NULL DEFAULT N'{}',
        [SyncedAtUtc] nvarchar(max) NOT NULL,
        CONSTRAINT [PK_lixinger_cn_operating_data] PRIMARY KEY ([RowKey])
    );
END;

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[lixinger_cn_operating_data]', N'U') AND [name] = N'IX_lixinger_cn_operating_data_StockCode')
CREATE INDEX [IX_lixinger_cn_operating_data_StockCode] ON [dbo].[lixinger_cn_operating_data] ([StockCode]);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[lixinger_cn_operating_data]', N'U') AND [name] = N'IX_lixinger_cn_operating_data_DataDate')
CREATE INDEX [IX_lixinger_cn_operating_data_DataDate] ON [dbo].[lixinger_cn_operating_data] ([DataDate]);
