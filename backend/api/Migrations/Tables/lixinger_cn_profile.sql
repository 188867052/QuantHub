CREATE TABLE IF NOT EXISTS [lixinger_cn_profile] (
    [RowKey] TEXT NOT NULL CONSTRAINT [PK_lixinger_cn_profile] PRIMARY KEY,
    [StockCode] TEXT NULL,
    [DataDate] TEXT NULL,
    [city] TEXT NULL,
    [province] TEXT NULL,
    [companyName] TEXT NULL,
    [historyStockNames] TEXT NULL,
    [actualControllerTypes] TEXT NULL,
    [actualControllerName] TEXT NULL,
    [PayloadJson] TEXT NOT NULL DEFAULT '{}',
    [SyncedAtUtc] TEXT NOT NULL
);

CREATE INDEX IF NOT EXISTS [IX_lixinger_cn_profile_StockCode] ON [lixinger_cn_profile] ([StockCode]);
CREATE INDEX IF NOT EXISTS [IX_lixinger_cn_profile_DataDate] ON [lixinger_cn_profile] ([DataDate]);
