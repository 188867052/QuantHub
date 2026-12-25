IF OBJECT_ID(N'[dbo].[lixinger_cn_candlestick]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[lixinger_cn_candlestick] (
        [RowKey] nvarchar(450) NOT NULL,
        [StockCode] nvarchar(450) NULL,
        [DataDate] nvarchar(450) NULL,
        [date] nvarchar(max) NULL,
        [open] float NULL,
        [close] float NULL,
        [high] float NULL,
        [low] float NULL,
        [volume] bigint NULL,
        [amount] bigint NULL,
        [change] float NULL,
        [to_r] float NULL,
        [PayloadJson] nvarchar(max) NOT NULL DEFAULT N'{}',
        [SyncedAtUtc] nvarchar(max) NOT NULL,
        CONSTRAINT [PK_lixinger_cn_candlestick] PRIMARY KEY ([RowKey])
    );
END;

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[lixinger_cn_candlestick]', N'U') AND [name] = N'IX_lixinger_cn_candlestick_StockCode')
CREATE INDEX [IX_lixinger_cn_candlestick_StockCode] ON [dbo].[lixinger_cn_candlestick] ([StockCode]);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[lixinger_cn_candlestick]', N'U') AND [name] = N'IX_lixinger_cn_candlestick_DataDate')
CREATE INDEX [IX_lixinger_cn_candlestick_DataDate] ON [dbo].[lixinger_cn_candlestick] ([DataDate]);
