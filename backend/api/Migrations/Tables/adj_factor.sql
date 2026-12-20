CREATE TABLE IF NOT EXISTS [adj_factor] (
    [RowKey] TEXT NOT NULL CONSTRAINT [PK_adj_factor] PRIMARY KEY,
    [StockCode] TEXT NULL,
    [DataDate] TEXT NULL,
    [adj_factor] REAL NULL,
    [PayloadJson] TEXT NOT NULL DEFAULT '{}',
    [SyncedAtUtc] TEXT NOT NULL
);

CREATE INDEX IF NOT EXISTS [IX_adj_factor_StockCode] ON [adj_factor] ([StockCode]);
CREATE INDEX IF NOT EXISTS [IX_adj_factor_DataDate] ON [adj_factor] ([DataDate]);
