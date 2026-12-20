CREATE TABLE IF NOT EXISTS [tdx_index] (
    [RowKey] TEXT NOT NULL CONSTRAINT [PK_tdx_index] PRIMARY KEY,
    [StockCode] TEXT NULL,
    [DataDate] TEXT NULL,
    [name] TEXT NULL,
    [idx_type] TEXT NULL,
    [idx_count] INTEGER NULL,
    [total_share] REAL NULL,
    [float_share] REAL NULL,
    [total_mv] REAL NULL,
    [float_mv] REAL NULL,
    [PayloadJson] TEXT NOT NULL DEFAULT '{}',
    [SyncedAtUtc] TEXT NOT NULL
);

CREATE INDEX IF NOT EXISTS [IX_tdx_index_StockCode] ON [tdx_index] ([StockCode]);
CREATE INDEX IF NOT EXISTS [IX_tdx_index_DataDate] ON [tdx_index] ([DataDate]);
