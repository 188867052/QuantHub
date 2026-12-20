CREATE TABLE IF NOT EXISTS [us_unemployment] (
    [RowKey] TEXT NOT NULL CONSTRAINT [PK_us_unemployment] PRIMARY KEY,
    [StockCode] TEXT NULL,
    [DataDate] TEXT NULL,
    [category] TEXT NULL,
    [frequency] TEXT NULL,
    [unit] TEXT NULL,
    [value] REAL NULL,
    [PayloadJson] TEXT NOT NULL DEFAULT '{}',
    [SyncedAtUtc] TEXT NOT NULL
);

CREATE INDEX IF NOT EXISTS [IX_us_unemployment_StockCode] ON [us_unemployment] ([StockCode]);
CREATE INDEX IF NOT EXISTS [IX_us_unemployment_DataDate] ON [us_unemployment] ([DataDate]);
