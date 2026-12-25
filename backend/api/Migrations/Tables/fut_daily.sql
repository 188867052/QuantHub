IF OBJECT_ID(N'[dbo].[fut_daily]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[fut_daily] (
        [RowKey] nvarchar(450) NOT NULL,
        [StockCode] nvarchar(450) NULL,
        [DataDate] nvarchar(450) NULL,
        [pre_close] float NULL,
        [pre_settle] float NULL,
        [open] float NULL,
        [high] float NULL,
        [low] float NULL,
        [close] float NULL,
        [settle] float NULL,
        [change1] float NULL,
        [change2] float NULL,
        [vol] float NULL,
        [amount] float NULL,
        [oi] float NULL,
        [oi_chg] float NULL,
        [delv_settle] float NULL,
        [PayloadJson] nvarchar(max) NOT NULL DEFAULT N'{}',
        [SyncedAtUtc] nvarchar(max) NOT NULL,
        CONSTRAINT [PK_fut_daily] PRIMARY KEY ([RowKey])
    );
END;

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[fut_daily]', N'U') AND [name] = N'IX_fut_daily_StockCode')
CREATE INDEX [IX_fut_daily_StockCode] ON [dbo].[fut_daily] ([StockCode]);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[fut_daily]', N'U') AND [name] = N'IX_fut_daily_DataDate')
CREATE INDEX [IX_fut_daily_DataDate] ON [dbo].[fut_daily] ([DataDate]);
