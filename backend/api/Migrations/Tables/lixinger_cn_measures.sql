CREATE TABLE IF NOT EXISTS [lixinger_cn_measures] (
    [RowKey] TEXT NOT NULL CONSTRAINT [PK_lixinger_cn_measures] PRIMARY KEY,
    [StockCode] TEXT NULL,
    [DataDate] TEXT NULL,
    [date] TEXT NULL,
    [type] TEXT NULL,
    [displayTypeText] TEXT NULL,
    [linkText] TEXT NULL,
    [linkUrl] TEXT NULL,
    [linkType] TEXT NULL,
    [referent] TEXT NULL,
    [PayloadJson] TEXT NOT NULL DEFAULT '{}',
    [SyncedAtUtc] TEXT NOT NULL
);

CREATE INDEX IF NOT EXISTS [IX_lixinger_cn_measures_StockCode] ON [lixinger_cn_measures] ([StockCode]);
CREATE INDEX IF NOT EXISTS [IX_lixinger_cn_measures_DataDate] ON [lixinger_cn_measures] ([DataDate]);
