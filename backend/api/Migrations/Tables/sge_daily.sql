IF OBJECT_ID(N'[dbo].[sge_daily]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[sge_daily] (
        [RowKey] nvarchar(450) NOT NULL,
        [StockCode] nvarchar(450) NULL,
        [DataDate] nvarchar(450) NULL,
        [close] float NULL,
        [open] float NULL,
        [high] float NULL,
        [low] float NULL,
        [price_avg] float NULL,
        [change] float NULL,
        [pct_change] float NULL,
        [vol] float NULL,
        [amount] float NULL,
        [oi] float NULL,
        [settle_vol] float NULL,
        [settle_dire] nvarchar(max) NULL,
        [PayloadJson] nvarchar(max) NOT NULL DEFAULT N'{}',
        [SyncedAtUtc] nvarchar(max) NOT NULL,
        CONSTRAINT [PK_sge_daily] PRIMARY KEY ([RowKey])
    );
END;

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[sge_daily]', N'U') AND [name] = N'IX_sge_daily_StockCode')
CREATE INDEX [IX_sge_daily_StockCode] ON [dbo].[sge_daily] ([StockCode]);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[sge_daily]', N'U') AND [name] = N'IX_sge_daily_DataDate')
CREATE INDEX [IX_sge_daily_DataDate] ON [dbo].[sge_daily] ([DataDate]);
