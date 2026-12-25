IF OBJECT_ID(N'[dbo].[fut_daily_adj]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[fut_daily_adj] (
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
        [exchange] nvarchar(max) NULL,
        [PayloadJson] nvarchar(max) NOT NULL DEFAULT N'{}',
        [SyncedAtUtc] nvarchar(max) NOT NULL,
        CONSTRAINT [PK_fut_daily_adj] PRIMARY KEY ([RowKey])
    );
END;

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[fut_daily_adj]', N'U') AND [name] = N'IX_fut_daily_adj_StockCode')
CREATE INDEX [IX_fut_daily_adj_StockCode] ON [dbo].[fut_daily_adj] ([StockCode]);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[fut_daily_adj]', N'U') AND [name] = N'IX_fut_daily_adj_DataDate')
CREATE INDEX [IX_fut_daily_adj_DataDate] ON [dbo].[fut_daily_adj] ([DataDate]);
