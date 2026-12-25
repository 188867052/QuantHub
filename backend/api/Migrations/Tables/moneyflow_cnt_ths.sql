IF OBJECT_ID(N'[dbo].[moneyflow_cnt_ths]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[moneyflow_cnt_ths] (
        [RowKey] nvarchar(450) NOT NULL,
        [StockCode] nvarchar(450) NULL,
        [DataDate] nvarchar(450) NULL,
        [name] nvarchar(max) NULL,
        [lead_stock] nvarchar(max) NULL,
        [close_price] float NULL,
        [pct_change] float NULL,
        [industry_index] float NULL,
        [company_num] bigint NULL,
        [pct_change_stock] float NULL,
        [net_buy_amount] float NULL,
        [net_sell_amount] float NULL,
        [net_amount] float NULL,
        [PayloadJson] nvarchar(max) NOT NULL DEFAULT N'{}',
        [SyncedAtUtc] nvarchar(max) NOT NULL,
        CONSTRAINT [PK_moneyflow_cnt_ths] PRIMARY KEY ([RowKey])
    );
END;

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[moneyflow_cnt_ths]', N'U') AND [name] = N'IX_moneyflow_cnt_ths_StockCode')
CREATE INDEX [IX_moneyflow_cnt_ths_StockCode] ON [dbo].[moneyflow_cnt_ths] ([StockCode]);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[moneyflow_cnt_ths]', N'U') AND [name] = N'IX_moneyflow_cnt_ths_DataDate')
CREATE INDEX [IX_moneyflow_cnt_ths_DataDate] ON [dbo].[moneyflow_cnt_ths] ([DataDate]);
