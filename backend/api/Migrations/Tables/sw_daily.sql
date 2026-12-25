IF OBJECT_ID(N'[dbo].[sw_daily]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[sw_daily] (
        [RowKey] nvarchar(450) NOT NULL,
        [StockCode] nvarchar(450) NULL,
        [DataDate] nvarchar(450) NULL,
        [name] nvarchar(max) NULL,
        [open] float NULL,
        [low] float NULL,
        [high] float NULL,
        [close] float NULL,
        [change] float NULL,
        [pct_change] float NULL,
        [vol] float NULL,
        [amount] float NULL,
        [pe] float NULL,
        [pb] float NULL,
        [float_mv] float NULL,
        [total_mv] float NULL,
        [PayloadJson] nvarchar(max) NOT NULL DEFAULT N'{}',
        [SyncedAtUtc] nvarchar(max) NOT NULL,
        CONSTRAINT [PK_sw_daily] PRIMARY KEY ([RowKey])
    );
END;

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[sw_daily]', N'U') AND [name] = N'IX_sw_daily_StockCode')
CREATE INDEX [IX_sw_daily_StockCode] ON [dbo].[sw_daily] ([StockCode]);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[sw_daily]', N'U') AND [name] = N'IX_sw_daily_DataDate')
CREATE INDEX [IX_sw_daily_DataDate] ON [dbo].[sw_daily] ([DataDate]);
