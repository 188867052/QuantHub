CREATE TABLE IF NOT EXISTS [us_rs] (
    [RowKey] TEXT NOT NULL CONSTRAINT [PK_us_rs] PRIMARY KEY,
    [StockCode] TEXT NULL,
    [DataDate] TEXT NULL,
    [category] TEXT NULL,
    [unit] TEXT NULL,
    [value] REAL NULL,
    [PayloadJson] TEXT NOT NULL DEFAULT '{}',
    [SyncedAtUtc] TEXT NOT NULL
);

CREATE INDEX IF NOT EXISTS [IX_us_rs_StockCode] ON [us_rs] ([StockCode]);
CREATE INDEX IF NOT EXISTS [IX_us_rs_DataDate] ON [us_rs] ([DataDate]);
