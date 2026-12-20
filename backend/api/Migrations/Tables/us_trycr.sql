CREATE TABLE IF NOT EXISTS [us_trycr] (
    [RowKey] TEXT NOT NULL CONSTRAINT [PK_us_trycr] PRIMARY KEY,
    [StockCode] TEXT NULL,
    [DataDate] TEXT NULL,
    [y5] REAL NULL,
    [y7] REAL NULL,
    [y10] REAL NULL,
    [y20] REAL NULL,
    [y30] REAL NULL,
    [PayloadJson] TEXT NOT NULL DEFAULT '{}',
    [SyncedAtUtc] TEXT NOT NULL
);

CREATE INDEX IF NOT EXISTS [IX_us_trycr_StockCode] ON [us_trycr] ([StockCode]);
CREATE INDEX IF NOT EXISTS [IX_us_trycr_DataDate] ON [us_trycr] ([DataDate]);
