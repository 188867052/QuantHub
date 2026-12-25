IF OBJECT_ID(N'[dbo].[kpl_list]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[kpl_list] (
        [RowKey] nvarchar(450) NOT NULL,
        [StockCode] nvarchar(450) NULL,
        [DataDate] nvarchar(450) NULL,
        [name] nvarchar(max) NULL,
        [lu_time] nvarchar(max) NULL,
        [ld_time] nvarchar(max) NULL,
        [open_time] nvarchar(max) NULL,
        [last_time] nvarchar(max) NULL,
        [lu_desc] nvarchar(max) NULL,
        [tag] nvarchar(max) NULL,
        [theme] nvarchar(max) NULL,
        [net_change] float NULL,
        [bid_amount] float NULL,
        [status] nvarchar(max) NULL,
        [bid_change] float NULL,
        [bid_turnover] float NULL,
        [lu_bid_vol] float NULL,
        [pct_chg] float NULL,
        [bid_pct_chg] float NULL,
        [rt_pct_chg] float NULL,
        [limit_order] float NULL,
        [amount] float NULL,
        [turnover_rate] float NULL,
        [free_float] float NULL,
        [lu_limit_order] float NULL,
        [PayloadJson] nvarchar(max) NOT NULL DEFAULT N'{}',
        [SyncedAtUtc] nvarchar(max) NOT NULL,
        CONSTRAINT [PK_kpl_list] PRIMARY KEY ([RowKey])
    );
END;

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[kpl_list]', N'U') AND [name] = N'IX_kpl_list_StockCode')
CREATE INDEX [IX_kpl_list_StockCode] ON [dbo].[kpl_list] ([StockCode]);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[kpl_list]', N'U') AND [name] = N'IX_kpl_list_DataDate')
CREATE INDEX [IX_kpl_list_DataDate] ON [dbo].[kpl_list] ([DataDate]);
