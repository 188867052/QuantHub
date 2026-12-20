CREATE TABLE IF NOT EXISTS [lixinger_cn_nolimit_shareholders] (
    [RowKey] TEXT NOT NULL CONSTRAINT [PK_lixinger_cn_nolimit_shareholders] PRIMARY KEY,
    [StockCode] TEXT NULL,
    [DataDate] TEXT NULL,
    [declarationDate] TEXT NULL,
    [date] TEXT NULL,
    [name] TEXT NULL,
    [shareholderCategory] TEXT NULL,
    [holdings] INTEGER NULL,
    [property] TEXT NULL,
    [properties] TEXT NULL,
    [shareholderCategories] TEXT NULL,
    [outstandingSharesA] INTEGER NULL,
    [proportionOfOutstandingSharesA] REAL NULL,
    [PayloadJson] TEXT NOT NULL DEFAULT '{}',
    [SyncedAtUtc] TEXT NOT NULL
);

CREATE INDEX IF NOT EXISTS [IX_lixinger_cn_nolimit_shareholders_StockCode] ON [lixinger_cn_nolimit_shareholders] ([StockCode]);
CREATE INDEX IF NOT EXISTS [IX_lixinger_cn_nolimit_shareholders_DataDate] ON [lixinger_cn_nolimit_shareholders] ([DataDate]);
