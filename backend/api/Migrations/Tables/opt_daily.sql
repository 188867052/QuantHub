IF OBJECT_ID(N'[dbo].[opt_daily]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[opt_daily] (
        [RowKey] nvarchar(450) NOT NULL,
        [StockCode] nvarchar(450) NULL,
        [DataDate] nvarchar(450) NULL,
        [exchange] nvarchar(max) NULL,
        [pre_settle] float NULL,
        [pre_close] float NULL,
        [open] float NULL,
        [high] float NULL,
        [low] float NULL,
        [close] float NULL,
        [settle] float NULL,
        [vol] float NULL,
        [amount] float NULL,
        [oi] float NULL,
        [PayloadJson] nvarchar(max) NOT NULL DEFAULT N'{}',
        [SyncedAtUtc] nvarchar(max) NOT NULL,
        CONSTRAINT [PK_opt_daily] PRIMARY KEY ([RowKey])
    );
END;

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[opt_daily]', N'U') AND [name] = N'IX_opt_daily_StockCode')
CREATE INDEX [IX_opt_daily_StockCode] ON [dbo].[opt_daily] ([StockCode]);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[opt_daily]', N'U') AND [name] = N'IX_opt_daily_DataDate')
CREATE INDEX [IX_opt_daily_DataDate] ON [dbo].[opt_daily] ([DataDate]);
