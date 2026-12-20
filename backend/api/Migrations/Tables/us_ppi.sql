CREATE TABLE IF NOT EXISTS [us_ppi] (
    [RowKey] TEXT NOT NULL CONSTRAINT [PK_us_ppi] PRIMARY KEY,
    [StockCode] TEXT NULL,
    [DataDate] TEXT NULL,
    [category] TEXT NULL,
    [unit] TEXT NULL,
    [value] REAL NULL,
    [PayloadJson] TEXT NOT NULL DEFAULT '{}',
    [SyncedAtUtc] TEXT NOT NULL
);

CREATE INDEX IF NOT EXISTS [IX_us_ppi_StockCode] ON [us_ppi] ([StockCode]);
CREATE INDEX IF NOT EXISTS [IX_us_ppi_DataDate] ON [us_ppi] ([DataDate]);
