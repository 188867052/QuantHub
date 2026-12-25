IF OBJECT_ID(N'[dbo].[moneyflow]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[moneyflow] (
        [RowKey] nvarchar(450) NOT NULL,
        [StockCode] nvarchar(450) NULL,
        [DataDate] nvarchar(450) NULL,
        [buy_sm_vol] bigint NULL,
        [buy_sm_amount] float NULL,
        [sell_sm_vol] bigint NULL,
        [sell_sm_amount] float NULL,
        [buy_md_vol] bigint NULL,
        [buy_md_amount] float NULL,
        [sell_md_vol] bigint NULL,
        [sell_md_amount] float NULL,
        [buy_lg_vol] bigint NULL,
        [buy_lg_amount] float NULL,
        [sell_lg_vol] bigint NULL,
        [sell_lg_amount] float NULL,
        [buy_elg_vol] bigint NULL,
        [buy_elg_amount] float NULL,
        [sell_elg_vol] bigint NULL,
        [sell_elg_amount] float NULL,
        [net_mf_vol] bigint NULL,
        [net_mf_amount] float NULL,
        [PayloadJson] nvarchar(max) NOT NULL DEFAULT N'{}',
        [SyncedAtUtc] nvarchar(max) NOT NULL,
        CONSTRAINT [PK_moneyflow] PRIMARY KEY ([RowKey])
    );
END;

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[moneyflow]', N'U') AND [name] = N'IX_moneyflow_StockCode')
CREATE INDEX [IX_moneyflow_StockCode] ON [dbo].[moneyflow] ([StockCode]);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[moneyflow]', N'U') AND [name] = N'IX_moneyflow_DataDate')
CREATE INDEX [IX_moneyflow_DataDate] ON [dbo].[moneyflow] ([DataDate]);
