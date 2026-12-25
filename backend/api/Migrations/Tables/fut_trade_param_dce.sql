IF OBJECT_ID(N'[dbo].[fut_trade_param_dce]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[fut_trade_param_dce] (
        [RowKey] nvarchar(450) NOT NULL,
        [StockCode] nvarchar(450) NULL,
        [DataDate] nvarchar(450) NULL,
        [exchange] nvarchar(max) NULL,
        [trade_type] nvarchar(max) NULL,
        [type] nvarchar(max) NULL,
        [spec_buy_rate] float NULL,
        [spec_buy] float NULL,
        [hedge_buy_rate] float NULL,
        [hedge_buy] float NULL,
        [rise_limit_rate] float NULL,
        [rise_limit] float NULL,
        [fall_limit] float NULL,
        [self_tot_buy_posi_quota] float NULL,
        [client_buy_posi_quota] float NULL,
        [self_tot_buy_posi_quota_ser_limit] float NULL,
        [client_buy_posi_quota_ser_limit] float NULL,
        [fut_code_limit] nvarchar(max) NULL,
        [variety_limit] nvarchar(max) NULL,
        [PayloadJson] nvarchar(max) NOT NULL DEFAULT N'{}',
        [SyncedAtUtc] nvarchar(max) NOT NULL,
        CONSTRAINT [PK_fut_trade_param_dce] PRIMARY KEY ([RowKey])
    );
END;

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[fut_trade_param_dce]', N'U') AND [name] = N'IX_fut_trade_param_dce_StockCode')
CREATE INDEX [IX_fut_trade_param_dce_StockCode] ON [dbo].[fut_trade_param_dce] ([StockCode]);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[fut_trade_param_dce]', N'U') AND [name] = N'IX_fut_trade_param_dce_DataDate')
CREATE INDEX [IX_fut_trade_param_dce_DataDate] ON [dbo].[fut_trade_param_dce] ([DataDate]);
