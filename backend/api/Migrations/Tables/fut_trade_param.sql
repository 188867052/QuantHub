CREATE TABLE IF NOT EXISTS [fut_trade_param] (
    [RowKey] TEXT NOT NULL CONSTRAINT [PK_fut_trade_param] PRIMARY KEY,
    [StockCode] TEXT NULL,
    [DataDate] TEXT NULL,
    [exchange] TEXT NULL,
    [trade_unit] TEXT NULL,
    [tick_size] TEXT NULL,
    [pre_settle_price] TEXT NULL,
    [price_limit] TEXT NULL,
    [position_limit] TEXT NULL,
    [trade_limit] TEXT NULL,
    [min_order_qty] TEXT NULL,
    [max_limit_order_qty] TEXT NULL,
    [max_market_order_qty] TEXT NULL,
    [PayloadJson] TEXT NOT NULL DEFAULT '{}',
    [SyncedAtUtc] TEXT NOT NULL
);

CREATE INDEX IF NOT EXISTS [IX_fut_trade_param_StockCode] ON [fut_trade_param] ([StockCode]);
CREATE INDEX IF NOT EXISTS [IX_fut_trade_param_DataDate] ON [fut_trade_param] ([DataDate]);
