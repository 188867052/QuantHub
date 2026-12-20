CREATE TABLE IF NOT EXISTS [gz_index] (
    [RowKey] TEXT NOT NULL CONSTRAINT [PK_gz_index] PRIMARY KEY,
    [StockCode] TEXT NULL,
    [DataDate] TEXT NULL,
    [d10_rate] REAL NULL,
    [m1_rate] REAL NULL,
    [m3_rate] REAL NULL,
    [m6_rate] REAL NULL,
    [m12_rate] REAL NULL,
    [long_rate] REAL NULL,
    [PayloadJson] TEXT NOT NULL DEFAULT '{}',
    [SyncedAtUtc] TEXT NOT NULL
);

CREATE INDEX IF NOT EXISTS [IX_gz_index_StockCode] ON [gz_index] ([StockCode]);
CREATE INDEX IF NOT EXISTS [IX_gz_index_DataDate] ON [gz_index] ([DataDate]);
