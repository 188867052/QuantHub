CREATE TABLE IF NOT EXISTS [ci_index_weight_d] (
    [RowKey] TEXT NOT NULL CONSTRAINT [PK_ci_index_weight_d] PRIMARY KEY,
    [StockCode] TEXT NULL,
    [DataDate] TEXT NULL,
    [con_code] TEXT NULL,
    [index_type] TEXT NULL,
    [weight] REAL NULL,
    [PayloadJson] TEXT NOT NULL DEFAULT '{}',
    [SyncedAtUtc] TEXT NOT NULL
);

CREATE INDEX IF NOT EXISTS [IX_ci_index_weight_d_StockCode] ON [ci_index_weight_d] ([StockCode]);
CREATE INDEX IF NOT EXISTS [IX_ci_index_weight_d_DataDate] ON [ci_index_weight_d] ([DataDate]);
