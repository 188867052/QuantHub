CREATE TABLE IF NOT EXISTS [fut_mapping] (
    [RowKey] TEXT NOT NULL CONSTRAINT [PK_fut_mapping] PRIMARY KEY,
    [StockCode] TEXT NULL,
    [DataDate] TEXT NULL,
    [mapping_ts_code] TEXT NULL,
    [PayloadJson] TEXT NOT NULL DEFAULT '{}',
    [SyncedAtUtc] TEXT NOT NULL
);

CREATE INDEX IF NOT EXISTS [IX_fut_mapping_StockCode] ON [fut_mapping] ([StockCode]);
CREATE INDEX IF NOT EXISTS [IX_fut_mapping_DataDate] ON [fut_mapping] ([DataDate]);
