CREATE TABLE IF NOT EXISTS [lixinger_cn_announcement] (
    [RowKey] TEXT NOT NULL CONSTRAINT [PK_lixinger_cn_announcement] PRIMARY KEY,
    [StockCode] TEXT NULL,
    [DataDate] TEXT NULL,
    [linkUrl] TEXT NULL,
    [date] TEXT NULL,
    [linkText] TEXT NULL,
    [linkType] TEXT NULL,
    [types] TEXT NULL,
    [PayloadJson] TEXT NOT NULL DEFAULT '{}',
    [SyncedAtUtc] TEXT NOT NULL
);

CREATE INDEX IF NOT EXISTS [IX_lixinger_cn_announcement_StockCode] ON [lixinger_cn_announcement] ([StockCode]);
CREATE INDEX IF NOT EXISTS [IX_lixinger_cn_announcement_DataDate] ON [lixinger_cn_announcement] ([DataDate]);
