CREATE TABLE IF NOT EXISTS [us_pce] (
    [RowKey] TEXT NOT NULL CONSTRAINT [PK_us_pce] PRIMARY KEY,
    [StockCode] TEXT NULL,
    [DataDate] TEXT NULL,
    [category] TEXT NULL,
    [unit] TEXT NULL,
    [value] REAL NULL,
    [PayloadJson] TEXT NOT NULL DEFAULT '{}',
    [SyncedAtUtc] TEXT NOT NULL
);

CREATE INDEX IF NOT EXISTS [IX_us_pce_StockCode] ON [us_pce] ([StockCode]);
CREATE INDEX IF NOT EXISTS [IX_us_pce_DataDate] ON [us_pce] ([DataDate]);
