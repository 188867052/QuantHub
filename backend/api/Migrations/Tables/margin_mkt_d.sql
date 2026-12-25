IF OBJECT_ID(N'[dbo].[margin_mkt_d]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[margin_mkt_d] (
        [RowKey] nvarchar(450) NOT NULL,
        [StockCode] nvarchar(450) NULL,
        [DataDate] nvarchar(450) NULL,
        [fin_balance] float NULL,
        [sec_balance] float NULL,
        [total_balance] float NULL,
        [balance_ratio] float NULL,
        [fin_buy_amt] float NULL,
        [sec_sell_amt] float NULL,
        [total_trade_amt] float NULL,
        [trade_amt_ratio] float NULL,
        [broker_num] nvarchar(max) NULL,
        [branch_num] nvarchar(max) NULL,
        [individual_investor_num] nvarchar(max) NULL,
        [institution_investor_num] nvarchar(max) NULL,
        [trading_investor_num] nvarchar(max) NULL,
        [debt_investor_num] nvarchar(max) NULL,
        [collateral_sec_mcap] float NULL,
        [collateral_cash] float NULL,
        [collateral_total] float NULL,
        [maintenance_ratio] float NULL,
        [PayloadJson] nvarchar(max) NOT NULL DEFAULT N'{}',
        [SyncedAtUtc] nvarchar(max) NOT NULL,
        CONSTRAINT [PK_margin_mkt_d] PRIMARY KEY ([RowKey])
    );
END;

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[margin_mkt_d]', N'U') AND [name] = N'IX_margin_mkt_d_StockCode')
CREATE INDEX [IX_margin_mkt_d_StockCode] ON [dbo].[margin_mkt_d] ([StockCode]);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[margin_mkt_d]', N'U') AND [name] = N'IX_margin_mkt_d_DataDate')
CREATE INDEX [IX_margin_mkt_d_DataDate] ON [dbo].[margin_mkt_d] ([DataDate]);
