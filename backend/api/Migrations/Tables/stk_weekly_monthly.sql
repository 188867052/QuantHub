IF OBJECT_ID(N'[dbo].[stk_weekly_monthly]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[stk_weekly_monthly] (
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
        [vol] float NULL,
        [amount] float NULL,
        [change] float NULL,
        [pct_chg] float NULL,
        [PayloadJson] nvarchar(max) NOT NULL DEFAULT N'{}',
        [SyncedAtUtc] nvarchar(max) NOT NULL,
        CONSTRAINT [PK_stk_weekly_monthly] PRIMARY KEY ([RowKey])
    );
END;

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[stk_weekly_monthly]', N'U') AND [name] = N'IX_stk_weekly_monthly_StockCode')
CREATE INDEX [IX_stk_weekly_monthly_StockCode] ON [dbo].[stk_weekly_monthly] ([StockCode]);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[stk_weekly_monthly]', N'U') AND [name] = N'IX_stk_weekly_monthly_DataDate')
CREATE INDEX [IX_stk_weekly_monthly_DataDate] ON [dbo].[stk_weekly_monthly] ([DataDate]);
