IF OBJECT_ID(N'[dbo].[cb_daily]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[cb_daily] (
        [RowKey] nvarchar(450) NOT NULL,
        [StockCode] nvarchar(450) NULL,
        [DataDate] nvarchar(450) NULL,
        [pre_close] float NULL,
        [open] float NULL,
        [high] float NULL,
        [low] float NULL,
        [close] float NULL,
        [change] float NULL,
        [pct_chg] float NULL,
        [vol] float NULL,
        [amount] float NULL,
        [bond_value] float NULL,
        [bond_over_rate] float NULL,
        [cb_value] float NULL,
        [cb_over_rate] float NULL,
        [PayloadJson] nvarchar(max) NOT NULL DEFAULT N'{}',
        [SyncedAtUtc] nvarchar(max) NOT NULL,
        CONSTRAINT [PK_cb_daily] PRIMARY KEY ([RowKey])
    );
END;

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[cb_daily]', N'U') AND [name] = N'IX_cb_daily_StockCode')
CREATE INDEX [IX_cb_daily_StockCode] ON [dbo].[cb_daily] ([StockCode]);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[cb_daily]', N'U') AND [name] = N'IX_cb_daily_DataDate')
CREATE INDEX [IX_cb_daily_DataDate] ON [dbo].[cb_daily] ([DataDate]);
