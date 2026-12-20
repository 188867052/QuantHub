CREATE TABLE IF NOT EXISTS [idx_anns] (
    [RowKey] TEXT NOT NULL CONSTRAINT [PK_idx_anns] PRIMARY KEY,
    [StockCode] TEXT NULL,
    [DataDate] TEXT NULL,
    [ann_date] TEXT NULL,
    [title] TEXT NULL,
    [url] TEXT NULL,
    [source] TEXT NULL,
    [type] TEXT NULL,
    [PayloadJson] TEXT NOT NULL DEFAULT '{}',
    [SyncedAtUtc] TEXT NOT NULL
);

CREATE INDEX IF NOT EXISTS [IX_idx_anns_StockCode] ON [idx_anns] ([StockCode]);
CREATE INDEX IF NOT EXISTS [IX_idx_anns_DataDate] ON [idx_anns] ([DataDate]);
