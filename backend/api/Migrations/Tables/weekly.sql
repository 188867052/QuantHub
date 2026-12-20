CREATE TABLE IF NOT EXISTS [weekly] (
    [RowKey] TEXT NOT NULL CONSTRAINT [PK_weekly] PRIMARY KEY,
    [StockCode] TEXT NULL,
    [DataDate] TEXT NULL,
    [close] REAL NULL,
    [open] REAL NULL,
    [high] REAL NULL,
    [low] REAL NULL,
    [pre_close] REAL NULL,
    [change] REAL NULL,
    [pct_chg] REAL NULL,
    [vol] REAL NULL,
    [amount] REAL NULL,
    [PayloadJson] TEXT NOT NULL DEFAULT '{}',
    [SyncedAtUtc] TEXT NOT NULL
);

CREATE INDEX IF NOT EXISTS [IX_weekly_StockCode] ON [weekly] ([StockCode]);
CREATE INDEX IF NOT EXISTS [IX_weekly_DataDate] ON [weekly] ([DataDate]);
