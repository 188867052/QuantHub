CREATE TABLE IF NOT EXISTS [vix_index] (
    [RowKey] TEXT NOT NULL CONSTRAINT [PK_vix_index] PRIMARY KEY,
    [StockCode] TEXT NULL,
    [DataDate] TEXT NULL,
    [high] TEXT NULL,
    [low] TEXT NULL,
    [open] TEXT NULL,
    [close] TEXT NULL,
    [pct_change] TEXT NULL,
    [PayloadJson] TEXT NOT NULL DEFAULT '{}',
    [SyncedAtUtc] TEXT NOT NULL
);

CREATE INDEX IF NOT EXISTS [IX_vix_index_StockCode] ON [vix_index] ([StockCode]);
CREATE INDEX IF NOT EXISTS [IX_vix_index_DataDate] ON [vix_index] ([DataDate]);
