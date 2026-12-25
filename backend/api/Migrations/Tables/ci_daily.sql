IF OBJECT_ID(N'[dbo].[ci_daily]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[ci_daily] (
        [RowKey] nvarchar(450) NOT NULL,
        [StockCode] nvarchar(450) NULL,
        [DataDate] nvarchar(450) NULL,
        [open] float NULL,
        [low] float NULL,
        [high] float NULL,
        [close] float NULL,
        [pre_close] float NULL,
        [change] float NULL,
        [pct_change] float NULL,
        [vol] float NULL,
        [amount] float NULL,
        [PayloadJson] nvarchar(max) NOT NULL DEFAULT N'{}',
        [SyncedAtUtc] nvarchar(max) NOT NULL,
        CONSTRAINT [PK_ci_daily] PRIMARY KEY ([RowKey])
    );
END;

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[ci_daily]', N'U') AND [name] = N'IX_ci_daily_StockCode')
CREATE INDEX [IX_ci_daily_StockCode] ON [dbo].[ci_daily] ([StockCode]);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[ci_daily]', N'U') AND [name] = N'IX_ci_daily_DataDate')
CREATE INDEX [IX_ci_daily_DataDate] ON [dbo].[ci_daily] ([DataDate]);
