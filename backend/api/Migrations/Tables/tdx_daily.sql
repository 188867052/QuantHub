IF OBJECT_ID(N'[dbo].[tdx_daily]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[tdx_daily] (
        [RowKey] nvarchar(450) NOT NULL,
        [StockCode] nvarchar(450) NULL,
        [DataDate] nvarchar(450) NULL,
        [close] float NULL,
        [open] float NULL,
        [high] float NULL,
        [low] float NULL,
        [pre_close] float NULL,
        [change] float NULL,
        [pct_change] float NULL,
        [vol] float NULL,
        [amount] float NULL,
        [rise] nvarchar(max) NULL,
        [vol_ratio] float NULL,
        [turnover_rate] float NULL,
        [swing] float NULL,
        [up_num] bigint NULL,
        [down_num] bigint NULL,
        [limit_up_num] bigint NULL,
        [limit_down_num] bigint NULL,
        [lu_days] bigint NULL,
        [mtd] float NULL,
        [ytd] float NULL,
        [pe] nvarchar(max) NULL,
        [pb] nvarchar(max) NULL,
        [float_mv] float NULL,
        [ab_total_mv] float NULL,
        [float_share] float NULL,
        [total_share] float NULL,
        [bm_buy_net] float NULL,
        [bm_buy_ratio] float NULL,
        [bm_net] float NULL,
        [bm_ratio] float NULL,
        [PayloadJson] nvarchar(max) NOT NULL DEFAULT N'{}',
        [SyncedAtUtc] nvarchar(max) NOT NULL,
        CONSTRAINT [PK_tdx_daily] PRIMARY KEY ([RowKey])
    );
END;

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[tdx_daily]', N'U') AND [name] = N'IX_tdx_daily_StockCode')
CREATE INDEX [IX_tdx_daily_StockCode] ON [dbo].[tdx_daily] ([StockCode]);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[tdx_daily]', N'U') AND [name] = N'IX_tdx_daily_DataDate')
CREATE INDEX [IX_tdx_daily_DataDate] ON [dbo].[tdx_daily] ([DataDate]);
