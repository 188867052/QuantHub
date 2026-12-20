CREATE TABLE IF NOT EXISTS [lixinger_cn_majority_shareholders] (
    [RowKey] TEXT NOT NULL CONSTRAINT [PK_lixinger_cn_majority_shareholders] PRIMARY KEY,
    [StockCode] TEXT NULL,
    [DataDate] TEXT NULL,
    [declarationDate] TEXT NULL,
    [date] TEXT NULL,
    [name] TEXT NULL,
    [shareholderCategory] TEXT NULL,
    [holdings] INTEGER NULL,
    [property] TEXT NULL,
    [shareholderCategories] TEXT NULL,
    [capitalization] INTEGER NULL,
    [proportionOfCapitalization] REAL NULL,
    [PayloadJson] TEXT NOT NULL DEFAULT '{}',
    [SyncedAtUtc] TEXT NOT NULL
);

CREATE INDEX IF NOT EXISTS [IX_lixinger_cn_majority_shareholders_StockCode] ON [lixinger_cn_majority_shareholders] ([StockCode]);
CREATE INDEX IF NOT EXISTS [IX_lixinger_cn_majority_shareholders_DataDate] ON [lixinger_cn_majority_shareholders] ([DataDate]);
