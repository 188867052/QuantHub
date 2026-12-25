IF OBJECT_ID(N'[dbo].[stk_week_month_adj]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[stk_week_month_adj] (
        [RowKey] nvarchar(450) NOT NULL,
        [StockCode] nvarchar(450) NULL,
        [DataDate] nvarchar(450) NULL,
        [end_date] nvarchar(max) NULL,
        [freq] nvarchar(max) NULL,
        [open] float NULL,
        [high] float NULL,
        [low] float NULL,
        [close] float NULL,
        [pre_close] float NULL,
        [open_qfq] float NULL,
        [high_qfq] float NULL,
        [low_qfq] float NULL,
        [close_qfq] float NULL,
        [open_hfq] float NULL,
        [high_hfq] float NULL,
        [low_hfq] float NULL,
        [close_hfq] float NULL,
        [vol] float NULL,
        [amount] float NULL,
        [change] float NULL,
        [pct_chg] float NULL,
        [PayloadJson] nvarchar(max) NOT NULL DEFAULT N'{}',
        [SyncedAtUtc] nvarchar(max) NOT NULL,
        CONSTRAINT [PK_stk_week_month_adj] PRIMARY KEY ([RowKey])
    );
END;

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[stk_week_month_adj]', N'U') AND [name] = N'IX_stk_week_month_adj_StockCode')
CREATE INDEX [IX_stk_week_month_adj_StockCode] ON [dbo].[stk_week_month_adj] ([StockCode]);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[stk_week_month_adj]', N'U') AND [name] = N'IX_stk_week_month_adj_DataDate')
CREATE INDEX [IX_stk_week_month_adj_DataDate] ON [dbo].[stk_week_month_adj] ([DataDate]);
