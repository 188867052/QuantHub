CREATE TABLE IF NOT EXISTS [lixinger_cn_shareholders_interaction] (
    [RowKey] TEXT NOT NULL CONSTRAINT [PK_lixinger_cn_shareholders_interaction] PRIMARY KEY,
    [StockCode] TEXT NULL,
    [DataDate] TEXT NULL,
    [publishUser] TEXT NULL,
    [publishContent] TEXT NULL,
    [declarationDate] TEXT NULL,
    [replyContent] TEXT NULL,
    [date] TEXT NULL,
    [PayloadJson] TEXT NOT NULL DEFAULT '{}',
    [SyncedAtUtc] TEXT NOT NULL
);

CREATE INDEX IF NOT EXISTS [IX_lixinger_cn_shareholders_interaction_StockCode] ON [lixinger_cn_shareholders_interaction] ([StockCode]);
CREATE INDEX IF NOT EXISTS [IX_lixinger_cn_shareholders_interaction_DataDate] ON [lixinger_cn_shareholders_interaction] ([DataDate]);
