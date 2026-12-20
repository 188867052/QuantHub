CREATE TABLE IF NOT EXISTS [index_weight] (
    [RowKey] TEXT NOT NULL CONSTRAINT [PK_index_weight] PRIMARY KEY,
    [StockCode] TEXT NULL,
    [DataDate] TEXT NULL,
    [index_code] TEXT NULL,
    [con_code] TEXT NULL,
    [weight] REAL NULL,
    [PayloadJson] TEXT NOT NULL DEFAULT '{}',
    [SyncedAtUtc] TEXT NOT NULL
);

CREATE INDEX IF NOT EXISTS [IX_index_weight_StockCode] ON [index_weight] ([StockCode]);
CREATE INDEX IF NOT EXISTS [IX_index_weight_DataDate] ON [index_weight] ([DataDate]);
