CREATE TABLE IF NOT EXISTS [fund_daily] (
    [RowKey] TEXT NOT NULL CONSTRAINT [PK_fund_daily] PRIMARY KEY,
    [StockCode] TEXT NULL,
    [DataDate] TEXT NULL,
    [open] REAL NULL,
    [high] REAL NULL,
    [low] REAL NULL,
    [close] REAL NULL,
    [pre_close] REAL NULL,
    [change] REAL NULL,
    [pct_chg] REAL NULL,
    [vol] REAL NULL,
    [amount] REAL NULL,
    [PayloadJson] TEXT NOT NULL DEFAULT '{}',
    [SyncedAtUtc] TEXT NOT NULL
);

CREATE INDEX IF NOT EXISTS [IX_fund_daily_StockCode] ON [fund_daily] ([StockCode]);
CREATE INDEX IF NOT EXISTS [IX_fund_daily_DataDate] ON [fund_daily] ([DataDate]);
