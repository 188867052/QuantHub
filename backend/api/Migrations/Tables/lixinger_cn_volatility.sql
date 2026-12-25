IF OBJECT_ID(N'[dbo].[lixinger_cn_volatility]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[lixinger_cn_volatility] (
        [RowKey] nvarchar(450) NOT NULL,
        [StockCode] nvarchar(450) NULL,
        [DataDate] nvarchar(450) NULL,
        [date] nvarchar(max) NULL,
        [value] float NULL,
        [PayloadJson] nvarchar(max) NOT NULL DEFAULT N'{}',
        [SyncedAtUtc] nvarchar(max) NOT NULL,
        CONSTRAINT [PK_lixinger_cn_volatility] PRIMARY KEY ([RowKey])
    );
END;

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[lixinger_cn_volatility]', N'U') AND [name] = N'IX_lixinger_cn_volatility_StockCode')
CREATE INDEX [IX_lixinger_cn_volatility_StockCode] ON [dbo].[lixinger_cn_volatility] ([StockCode]);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[lixinger_cn_volatility]', N'U') AND [name] = N'IX_lixinger_cn_volatility_DataDate')
CREATE INDEX [IX_lixinger_cn_volatility_DataDate] ON [dbo].[lixinger_cn_volatility] ([DataDate]);
