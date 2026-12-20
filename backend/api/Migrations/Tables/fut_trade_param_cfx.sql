CREATE TABLE IF NOT EXISTS [fut_trade_param_cfx] (
    [RowKey] TEXT NOT NULL CONSTRAINT [PK_fut_trade_param_cfx] PRIMARY KEY,
    [StockCode] TEXT NULL,
    [DataDate] TEXT NULL,
    [exchange] TEXT NULL,
    [trade_type] TEXT NULL,
    [trade_month] TEXT NULL,
    [listing_date] TEXT NULL,
    [product_id] TEXT NULL,
    [upper_limit] TEXT NULL,
    [lower_limit] TEXT NULL,
    [end_trade_date] TEXT NULL,
    [basis_price] TEXT NULL,
    [long_limit] TEXT NULL,
    [upper_limit_price] TEXT NULL,
    [lower_limit_price] TEXT NULL,
    [PayloadJson] TEXT NOT NULL DEFAULT '{}',
    [SyncedAtUtc] TEXT NOT NULL
);

CREATE INDEX IF NOT EXISTS [IX_fut_trade_param_cfx_StockCode] ON [fut_trade_param_cfx] ([StockCode]);
CREATE INDEX IF NOT EXISTS [IX_fut_trade_param_cfx_DataDate] ON [fut_trade_param_cfx] ([DataDate]);
