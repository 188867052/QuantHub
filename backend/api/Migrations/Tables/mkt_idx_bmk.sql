CREATE TABLE IF NOT EXISTS [mkt_idx_bmk] (
    [RowKey] TEXT NOT NULL CONSTRAINT [PK_mkt_idx_bmk] PRIMARY KEY,
    [StockCode] TEXT NULL,
    [DataDate] TEXT NULL,
    [symbol] TEXT NULL,
    [name] TEXT NULL,
    [fullname] TEXT NULL,
    [bmk_level] TEXT NULL,
    [bmk_type] TEXT NULL,
    [bmk_src] TEXT NULL,
    [idx_type] TEXT NULL,
    [PayloadJson] TEXT NOT NULL DEFAULT '{}',
    [SyncedAtUtc] TEXT NOT NULL
);

CREATE INDEX IF NOT EXISTS [IX_mkt_idx_bmk_StockCode] ON [mkt_idx_bmk] ([StockCode]);
CREATE INDEX IF NOT EXISTS [IX_mkt_idx_bmk_DataDate] ON [mkt_idx_bmk] ([DataDate]);
