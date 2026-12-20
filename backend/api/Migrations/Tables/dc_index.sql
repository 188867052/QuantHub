CREATE TABLE IF NOT EXISTS [dc_index] (
    [RowKey] TEXT NOT NULL CONSTRAINT [PK_dc_index] PRIMARY KEY,
    [StockCode] TEXT NULL,
    [DataDate] TEXT NULL,
    [name] TEXT NULL,
    [leading] TEXT NULL,
    [leading_code] TEXT NULL,
    [pct_change] REAL NULL,
    [leading_pct] REAL NULL,
    [total_mv] REAL NULL,
    [turnover_rate] REAL NULL,
    [up_num] INTEGER NULL,
    [down_num] INTEGER NULL,
    [idx_type] TEXT NULL,
    [level] TEXT NULL,
    [PayloadJson] TEXT NOT NULL DEFAULT '{}',
    [SyncedAtUtc] TEXT NOT NULL
);

CREATE INDEX IF NOT EXISTS [IX_dc_index_StockCode] ON [dc_index] ([StockCode]);
CREATE INDEX IF NOT EXISTS [IX_dc_index_DataDate] ON [dc_index] ([DataDate]);
