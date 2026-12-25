IF OBJECT_ID(N'[dbo].[fund_portfolio]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[fund_portfolio] (
        [RowKey] nvarchar(450) NOT NULL,
        [StockCode] nvarchar(450) NULL,
        [DataDate] nvarchar(450) NULL,
        [ann_date] nvarchar(max) NULL,
        [end_date] nvarchar(max) NULL,
        [symbol] nvarchar(max) NULL,
        [mkv] float NULL,
        [amount] float NULL,
        [stk_mkv_ratio] float NULL,
        [stk_float_ratio] float NULL,
        [PayloadJson] nvarchar(max) NOT NULL DEFAULT N'{}',
        [SyncedAtUtc] nvarchar(max) NOT NULL,
        CONSTRAINT [PK_fund_portfolio] PRIMARY KEY ([RowKey])
    );
END;

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[fund_portfolio]', N'U') AND [name] = N'IX_fund_portfolio_StockCode')
CREATE INDEX [IX_fund_portfolio_StockCode] ON [dbo].[fund_portfolio] ([StockCode]);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[fund_portfolio]', N'U') AND [name] = N'IX_fund_portfolio_DataDate')
CREATE INDEX [IX_fund_portfolio_DataDate] ON [dbo].[fund_portfolio] ([DataDate]);
