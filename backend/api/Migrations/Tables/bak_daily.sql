IF OBJECT_ID(N'[dbo].[bak_daily]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[bak_daily] (
        [RowKey] nvarchar(450) NOT NULL,
        [StockCode] nvarchar(450) NULL,
        [DataDate] nvarchar(450) NULL,
        [name] nvarchar(max) NULL,
        [pct_change] float NULL,
        [close] float NULL,
        [change] float NULL,
        [open] float NULL,
        [high] float NULL,
        [low] float NULL,
        [pre_close] float NULL,
        [vol_ratio] float NULL,
        [turn_over] float NULL,
        [swing] float NULL,
        [vol] float NULL,
        [amount] float NULL,
        [selling] float NULL,
        [buying] float NULL,
        [total_share] float NULL,
        [float_share] float NULL,
        [pe] float NULL,
        [industry] nvarchar(max) NULL,
        [area] nvarchar(max) NULL,
        [float_mv] float NULL,
        [total_mv] float NULL,
        [avg_price] float NULL,
        [strength] float NULL,
        [activity] float NULL,
        [avg_turnover] float NULL,
        [attack] float NULL,
        [interval_3] float NULL,
        [interval_6] float NULL,
        [PayloadJson] nvarchar(max) NOT NULL DEFAULT N'{}',
        [SyncedAtUtc] nvarchar(max) NOT NULL,
        CONSTRAINT [PK_bak_daily] PRIMARY KEY ([RowKey])
    );
END;

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[bak_daily]', N'U') AND [name] = N'IX_bak_daily_StockCode')
CREATE INDEX [IX_bak_daily_StockCode] ON [dbo].[bak_daily] ([StockCode]);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[bak_daily]', N'U') AND [name] = N'IX_bak_daily_DataDate')
CREATE INDEX [IX_bak_daily_DataDate] ON [dbo].[bak_daily] ([DataDate]);
