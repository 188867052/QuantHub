CREATE TABLE IF NOT EXISTS [lixinger_cn_industries] (
    [RowKey] TEXT NOT NULL CONSTRAINT [PK_lixinger_cn_industries] PRIMARY KEY,
    [StockCode] TEXT NULL,
    [DataDate] TEXT NULL,
    [areaCode] TEXT NULL,
    [source] TEXT NULL,
    [name] TEXT NULL,
    [PayloadJson] TEXT NOT NULL DEFAULT '{}',
    [SyncedAtUtc] TEXT NOT NULL
);

CREATE INDEX IF NOT EXISTS [IX_lixinger_cn_industries_StockCode] ON [lixinger_cn_industries] ([StockCode]);
CREATE INDEX IF NOT EXISTS [IX_lixinger_cn_industries_DataDate] ON [lixinger_cn_industries] ([DataDate]);
