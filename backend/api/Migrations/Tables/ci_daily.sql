CREATE TABLE IF NOT EXISTS [ci_daily] (
    [RowKey] TEXT NOT NULL CONSTRAINT [PK_ci_daily] PRIMARY KEY,
    [StockCode] TEXT NULL,
    [DataDate] TEXT NULL,
    [open] REAL NULL,
    [low] REAL NULL,
    [high] REAL NULL,
    [close] REAL NULL,
    [pre_close] REAL NULL,
    [change] REAL NULL,
    [pct_change] REAL NULL,
    [vol] REAL NULL,
    [amount] REAL NULL,
    [PayloadJson] TEXT NOT NULL DEFAULT '{}',
    [SyncedAtUtc] TEXT NOT NULL
);

CREATE INDEX IF NOT EXISTS [IX_ci_daily_StockCode] ON [ci_daily] ([StockCode]);
CREATE INDEX IF NOT EXISTS [IX_ci_daily_DataDate] ON [ci_daily] ([DataDate]);
