IF OBJECT_ID(N'[dbo].[fut_trade_param_cfx]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[fut_trade_param_cfx] (
        [RowKey] nvarchar(450) NOT NULL,
        [StockCode] nvarchar(450) NULL,
        [DataDate] nvarchar(450) NULL,
        [exchange] nvarchar(max) NULL,
        [trade_type] nvarchar(max) NULL,
        [trade_month] nvarchar(max) NULL,
        [listing_date] nvarchar(max) NULL,
        [product_id] nvarchar(max) NULL,
        [upper_limit] nvarchar(max) NULL,
        [lower_limit] nvarchar(max) NULL,
        [end_trade_date] nvarchar(max) NULL,
        [basis_price] nvarchar(max) NULL,
        [long_limit] nvarchar(max) NULL,
        [upper_limit_price] nvarchar(max) NULL,
        [lower_limit_price] nvarchar(max) NULL,
        [PayloadJson] nvarchar(max) NOT NULL DEFAULT N'{}',
        [SyncedAtUtc] nvarchar(max) NOT NULL,
        CONSTRAINT [PK_fut_trade_param_cfx] PRIMARY KEY ([RowKey])
    );
END;

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[fut_trade_param_cfx]', N'U') AND [name] = N'IX_fut_trade_param_cfx_StockCode')
CREATE INDEX [IX_fut_trade_param_cfx_StockCode] ON [dbo].[fut_trade_param_cfx] ([StockCode]);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[fut_trade_param_cfx]', N'U') AND [name] = N'IX_fut_trade_param_cfx_DataDate')
CREATE INDEX [IX_fut_trade_param_cfx_DataDate] ON [dbo].[fut_trade_param_cfx] ([DataDate]);
