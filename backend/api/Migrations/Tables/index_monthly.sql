CREATE TABLE IF NOT EXISTS [index_monthly] (
    [RowKey] TEXT NOT NULL CONSTRAINT [PK_index_monthly] PRIMARY KEY,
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

CREATE INDEX IF NOT EXISTS [IX_index_monthly_StockCode] ON [index_monthly] ([StockCode]);
CREATE INDEX IF NOT EXISTS [IX_index_monthly_DataDate] ON [index_monthly] ([DataDate]);
