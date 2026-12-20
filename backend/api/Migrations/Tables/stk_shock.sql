CREATE TABLE IF NOT EXISTS [stk_shock] (
    [RowKey] TEXT NOT NULL CONSTRAINT [PK_stk_shock] PRIMARY KEY,
    [StockCode] TEXT NULL,
    [DataDate] TEXT NULL,
    [name] TEXT NULL,
    [trade_market] TEXT NULL,
    [reason] TEXT NULL,
    [period] TEXT NULL,
    [PayloadJson] TEXT NOT NULL DEFAULT '{}',
    [SyncedAtUtc] TEXT NOT NULL
);

CREATE INDEX IF NOT EXISTS [IX_stk_shock_StockCode] ON [stk_shock] ([StockCode]);
CREATE INDEX IF NOT EXISTS [IX_stk_shock_DataDate] ON [stk_shock] ([DataDate]);
