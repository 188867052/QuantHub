CREATE TABLE IF NOT EXISTS [us_hs] (
    [RowKey] TEXT NOT NULL CONSTRAINT [PK_us_hs] PRIMARY KEY,
    [StockCode] TEXT NULL,
    [DataDate] TEXT NULL,
    [category] TEXT NULL,
    [unit] TEXT NULL,
    [value] REAL NULL,
    [PayloadJson] TEXT NOT NULL DEFAULT '{}',
    [SyncedAtUtc] TEXT NOT NULL
);

CREATE INDEX IF NOT EXISTS [IX_us_hs_StockCode] ON [us_hs] ([StockCode]);
CREATE INDEX IF NOT EXISTS [IX_us_hs_DataDate] ON [us_hs] ([DataDate]);
