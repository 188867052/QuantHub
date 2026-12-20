CREATE TABLE IF NOT EXISTS [lixinger_cn_fund_collection_shareholders] (
    [RowKey] TEXT NOT NULL CONSTRAINT [PK_lixinger_cn_fund_collection_shareholders] PRIMARY KEY,
    [StockCode] TEXT NULL,
    [DataDate] TEXT NULL,
    [date] TEXT NULL,
    [marketCap] INTEGER NULL,
    [holdings] INTEGER NULL,
    [name] TEXT NULL,
    [fundCollectionCode] TEXT NULL,
    [outstandingSharesA] INTEGER NULL,
    [proportionOfOutstandingSharesA] REAL NULL,
    [PayloadJson] TEXT NOT NULL DEFAULT '{}',
    [SyncedAtUtc] TEXT NOT NULL
);

CREATE INDEX IF NOT EXISTS [IX_lixinger_cn_fund_collection_shareholders_StockCode] ON [lixinger_cn_fund_collection_shareholders] ([StockCode]);
CREATE INDEX IF NOT EXISTS [IX_lixinger_cn_fund_collection_shareholders_DataDate] ON [lixinger_cn_fund_collection_shareholders] ([DataDate]);
