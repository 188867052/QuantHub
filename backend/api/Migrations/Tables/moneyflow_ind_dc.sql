IF OBJECT_ID(N'[dbo].[moneyflow_ind_dc]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[moneyflow_ind_dc] (
        [RowKey] nvarchar(450) NOT NULL,
        [StockCode] nvarchar(450) NULL,
        [DataDate] nvarchar(450) NULL,
        [content_type] nvarchar(max) NULL,
        [name] nvarchar(max) NULL,
        [pct_change] float NULL,
        [close] float NULL,
        [net_amount] float NULL,
        [net_amount_rate] float NULL,
        [buy_elg_amount] float NULL,
        [buy_elg_amount_rate] float NULL,
        [buy_lg_amount] float NULL,
        [buy_lg_amount_rate] float NULL,
        [buy_md_amount] float NULL,
        [buy_md_amount_rate] float NULL,
        [buy_sm_amount] float NULL,
        [buy_sm_amount_rate] float NULL,
        [buy_sm_amount_stock] nvarchar(max) NULL,
        [rank] bigint NULL,
        [PayloadJson] nvarchar(max) NOT NULL DEFAULT N'{}',
        [SyncedAtUtc] nvarchar(max) NOT NULL,
        CONSTRAINT [PK_moneyflow_ind_dc] PRIMARY KEY ([RowKey])
    );
END;

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[moneyflow_ind_dc]', N'U') AND [name] = N'IX_moneyflow_ind_dc_StockCode')
CREATE INDEX [IX_moneyflow_ind_dc_StockCode] ON [dbo].[moneyflow_ind_dc] ([StockCode]);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[moneyflow_ind_dc]', N'U') AND [name] = N'IX_moneyflow_ind_dc_DataDate')
CREATE INDEX [IX_moneyflow_ind_dc_DataDate] ON [dbo].[moneyflow_ind_dc] ([DataDate]);
