IF OBJECT_ID(N'[dbo].[moneyflow_ths]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[moneyflow_ths] (
        [RowKey] nvarchar(450) NOT NULL,
        [StockCode] nvarchar(450) NULL,
        [DataDate] nvarchar(450) NULL,
        [name] nvarchar(max) NULL,
        [pct_change] float NULL,
        [latest] float NULL,
        [net_amount] float NULL,
        [net_d5_amount] float NULL,
        [buy_lg_amount] float NULL,
        [buy_lg_amount_rate] float NULL,
        [buy_md_amount] float NULL,
        [buy_md_amount_rate] float NULL,
        [buy_sm_amount] float NULL,
        [buy_sm_amount_rate] float NULL,
        [PayloadJson] nvarchar(max) NOT NULL DEFAULT N'{}',
        [SyncedAtUtc] nvarchar(max) NOT NULL,
        CONSTRAINT [PK_moneyflow_ths] PRIMARY KEY ([RowKey])
    );
END;

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[moneyflow_ths]', N'U') AND [name] = N'IX_moneyflow_ths_StockCode')
CREATE INDEX [IX_moneyflow_ths_StockCode] ON [dbo].[moneyflow_ths] ([StockCode]);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[moneyflow_ths]', N'U') AND [name] = N'IX_moneyflow_ths_DataDate')
CREATE INDEX [IX_moneyflow_ths_DataDate] ON [dbo].[moneyflow_ths] ([DataDate]);
