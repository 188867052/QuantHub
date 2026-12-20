CREATE TABLE IF NOT EXISTS [lixinger_cn_inquiry] (
    [RowKey] TEXT NOT NULL CONSTRAINT [PK_lixinger_cn_inquiry] PRIMARY KEY,
    [StockCode] TEXT NULL,
    [DataDate] TEXT NULL,
    [date] TEXT NULL,
    [type] TEXT NULL,
    [displayTypeText] TEXT NULL,
    [linkUrl] TEXT NULL,
    [linkType] TEXT NULL,
    [PayloadJson] TEXT NOT NULL DEFAULT '{}',
    [SyncedAtUtc] TEXT NOT NULL
);

CREATE INDEX IF NOT EXISTS [IX_lixinger_cn_inquiry_StockCode] ON [lixinger_cn_inquiry] ([StockCode]);
CREATE INDEX IF NOT EXISTS [IX_lixinger_cn_inquiry_DataDate] ON [lixinger_cn_inquiry] ([DataDate]);
