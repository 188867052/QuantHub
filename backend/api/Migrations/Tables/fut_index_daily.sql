CREATE TABLE IF NOT EXISTS [fut_index_daily] (
    [RowKey] TEXT NOT NULL CONSTRAINT [PK_fut_index_daily] PRIMARY KEY,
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

CREATE INDEX IF NOT EXISTS [IX_fut_index_daily_StockCode] ON [fut_index_daily] ([StockCode]);
CREATE INDEX IF NOT EXISTS [IX_fut_index_daily_DataDate] ON [fut_index_daily] ([DataDate]);
