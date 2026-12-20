CREATE TABLE IF NOT EXISTS [index_global] (
    [RowKey] TEXT NOT NULL CONSTRAINT [PK_index_global] PRIMARY KEY,
    [StockCode] TEXT NULL,
    [DataDate] TEXT NULL,
    [open] REAL NULL,
    [close] REAL NULL,
    [high] REAL NULL,
    [low] REAL NULL,
    [pre_close] REAL NULL,
    [change] REAL NULL,
    [pct_chg] REAL NULL,
    [swing] REAL NULL,
    [vol] REAL NULL,
    [amount] REAL NULL,
    [PayloadJson] TEXT NOT NULL DEFAULT '{}',
    [SyncedAtUtc] TEXT NOT NULL
);

CREATE INDEX IF NOT EXISTS [IX_index_global_StockCode] ON [index_global] ([StockCode]);
CREATE INDEX IF NOT EXISTS [IX_index_global_DataDate] ON [index_global] ([DataDate]);
