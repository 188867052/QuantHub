CREATE TABLE IF NOT EXISTS [us_pmi] (
    [RowKey] TEXT NOT NULL CONSTRAINT [PK_us_pmi] PRIMARY KEY,
    [StockCode] TEXT NULL,
    [DataDate] TEXT NULL,
    [category] TEXT NULL,
    [unit] TEXT NULL,
    [value] REAL NULL,
    [PayloadJson] TEXT NOT NULL DEFAULT '{}',
    [SyncedAtUtc] TEXT NOT NULL
);

CREATE INDEX IF NOT EXISTS [IX_us_pmi_StockCode] ON [us_pmi] ([StockCode]);
CREATE INDEX IF NOT EXISTS [IX_us_pmi_DataDate] ON [us_pmi] ([DataDate]);
