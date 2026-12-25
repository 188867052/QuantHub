IF OBJECT_ID(N'[dbo].[stk_funding_kofia]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[stk_funding_kofia] (
        [RowKey] nvarchar(450) NOT NULL,
        [StockCode] nvarchar(450) NULL,
        [DataDate] nvarchar(450) NULL,
        [investor_deposits] float NULL,
        [investor_deposits_deriv] float NULL,
        [rp_sales_balance] float NULL,
        [brokerage_receivables] float NULL,
        [liquidated_amount] float NULL,
        [liq_to_recv_ratio] float NULL,
        [PayloadJson] nvarchar(max) NOT NULL DEFAULT N'{}',
        [SyncedAtUtc] nvarchar(max) NOT NULL,
        CONSTRAINT [PK_stk_funding_kofia] PRIMARY KEY ([RowKey])
    );
END;

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[stk_funding_kofia]', N'U') AND [name] = N'IX_stk_funding_kofia_StockCode')
CREATE INDEX [IX_stk_funding_kofia_StockCode] ON [dbo].[stk_funding_kofia] ([StockCode]);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[stk_funding_kofia]', N'U') AND [name] = N'IX_stk_funding_kofia_DataDate')
CREATE INDEX [IX_stk_funding_kofia_DataDate] ON [dbo].[stk_funding_kofia] ([DataDate]);
