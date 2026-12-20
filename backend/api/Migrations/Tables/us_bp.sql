CREATE TABLE IF NOT EXISTS [us_bp] (
    [RowKey] TEXT NOT NULL CONSTRAINT [PK_us_bp] PRIMARY KEY,
    [StockCode] TEXT NULL,
    [DataDate] TEXT NULL,
    [category] TEXT NULL,
    [unit] TEXT NULL,
    [value] REAL NULL,
    [PayloadJson] TEXT NOT NULL DEFAULT '{}',
    [SyncedAtUtc] TEXT NOT NULL
);

CREATE INDEX IF NOT EXISTS [IX_us_bp_StockCode] ON [us_bp] ([StockCode]);
CREATE INDEX IF NOT EXISTS [IX_us_bp_DataDate] ON [us_bp] ([DataDate]);
