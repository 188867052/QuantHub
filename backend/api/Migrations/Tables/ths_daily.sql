IF OBJECT_ID(N'[dbo].[ths_daily]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[ths_daily] (
        [RowKey] nvarchar(450) NOT NULL,
        [StockCode] nvarchar(450) NULL,
        [DataDate] nvarchar(450) NULL,
        [close] float NULL,
        [open] float NULL,
        [high] float NULL,
        [low] float NULL,
        [pre_close] float NULL,
        [avg_price] float NULL,
        [change] float NULL,
        [pct_change] float NULL,
        [vol] float NULL,
        [turnover_rate] float NULL,
        [total_mv] float NULL,
        [float_mv] float NULL,
        [PayloadJson] nvarchar(max) NOT NULL DEFAULT N'{}',
        [SyncedAtUtc] nvarchar(max) NOT NULL,
        CONSTRAINT [PK_ths_daily] PRIMARY KEY ([RowKey])
    );
END;

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[ths_daily]', N'U') AND [name] = N'IX_ths_daily_StockCode')
CREATE INDEX [IX_ths_daily_StockCode] ON [dbo].[ths_daily] ([StockCode]);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[ths_daily]', N'U') AND [name] = N'IX_ths_daily_DataDate')
CREATE INDEX [IX_ths_daily_DataDate] ON [dbo].[ths_daily] ([DataDate]);
