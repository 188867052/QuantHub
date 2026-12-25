IF OBJECT_ID(N'[dbo].[fx_daily]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[fx_daily] (
        [RowKey] nvarchar(450) NOT NULL,
        [StockCode] nvarchar(450) NULL,
        [DataDate] nvarchar(450) NULL,
        [bid_open] float NULL,
        [bid_close] float NULL,
        [bid_high] float NULL,
        [bid_low] float NULL,
        [ask_open] float NULL,
        [ask_close] float NULL,
        [ask_high] float NULL,
        [ask_low] float NULL,
        [tick_qty] bigint NULL,
        [exchange] nvarchar(max) NULL,
        [PayloadJson] nvarchar(max) NOT NULL DEFAULT N'{}',
        [SyncedAtUtc] nvarchar(max) NOT NULL,
        CONSTRAINT [PK_fx_daily] PRIMARY KEY ([RowKey])
    );
END;

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[fx_daily]', N'U') AND [name] = N'IX_fx_daily_StockCode')
CREATE INDEX [IX_fx_daily_StockCode] ON [dbo].[fx_daily] ([StockCode]);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[fx_daily]', N'U') AND [name] = N'IX_fx_daily_DataDate')
CREATE INDEX [IX_fx_daily_DataDate] ON [dbo].[fx_daily] ([DataDate]);
