CREATE TABLE IF NOT EXISTS [fund_portfolio] (
    [RowKey] TEXT NOT NULL CONSTRAINT [PK_fund_portfolio] PRIMARY KEY,
    [StockCode] TEXT NULL,
    [DataDate] TEXT NULL,
    [ann_date] TEXT NULL,
    [end_date] TEXT NULL,
    [symbol] TEXT NULL,
    [mkv] REAL NULL,
    [amount] REAL NULL,
    [stk_mkv_ratio] REAL NULL,
    [stk_float_ratio] REAL NULL,
    [PayloadJson] TEXT NOT NULL DEFAULT '{}',
    [SyncedAtUtc] TEXT NOT NULL
);

CREATE INDEX IF NOT EXISTS [IX_fund_portfolio_StockCode] ON [fund_portfolio] ([StockCode]);
CREATE INDEX IF NOT EXISTS [IX_fund_portfolio_DataDate] ON [fund_portfolio] ([DataDate]);
