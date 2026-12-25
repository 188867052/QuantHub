IF OBJECT_ID(N'[dbo].[fut_trade_param]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[fut_trade_param] (
        [RowKey] nvarchar(450) NOT NULL,
        [StockCode] nvarchar(450) NULL,
        [DataDate] nvarchar(450) NULL,
        [exchange] nvarchar(max) NULL,
        [trade_unit] nvarchar(max) NULL,
        [tick_size] nvarchar(max) NULL,
        [pre_settle_price] nvarchar(max) NULL,
        [price_limit] nvarchar(max) NULL,
        [position_limit] nvarchar(max) NULL,
        [trade_limit] nvarchar(max) NULL,
        [min_order_qty] nvarchar(max) NULL,
        [max_limit_order_qty] nvarchar(max) NULL,
        [max_market_order_qty] nvarchar(max) NULL,
        [PayloadJson] nvarchar(max) NOT NULL DEFAULT N'{}',
        [SyncedAtUtc] nvarchar(max) NOT NULL,
        CONSTRAINT [PK_fut_trade_param] PRIMARY KEY ([RowKey])
    );
END;

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[fut_trade_param]', N'U') AND [name] = N'IX_fut_trade_param_StockCode')
CREATE INDEX [IX_fut_trade_param_StockCode] ON [dbo].[fut_trade_param] ([StockCode]);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[fut_trade_param]', N'U') AND [name] = N'IX_fut_trade_param_DataDate')
CREATE INDEX [IX_fut_trade_param_DataDate] ON [dbo].[fut_trade_param] ([DataDate]);
