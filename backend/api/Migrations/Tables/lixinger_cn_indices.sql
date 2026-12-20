CREATE TABLE IF NOT EXISTS [lixinger_cn_indices] (
    [RowKey] TEXT NOT NULL CONSTRAINT [PK_lixinger_cn_indices] PRIMARY KEY,
    [StockCode] TEXT NULL,
    [DataDate] TEXT NULL,
    [areaCode] TEXT NULL,
    [source] TEXT NULL,
    [name] TEXT NULL,
    [PayloadJson] TEXT NOT NULL DEFAULT '{}',
    [SyncedAtUtc] TEXT NOT NULL
);

CREATE INDEX IF NOT EXISTS [IX_lixinger_cn_indices_StockCode] ON [lixinger_cn_indices] ([StockCode]);
CREATE INDEX IF NOT EXISTS [IX_lixinger_cn_indices_DataDate] ON [lixinger_cn_indices] ([DataDate]);
