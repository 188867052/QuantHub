CREATE TABLE IF NOT EXISTS [lixinger_cn_fund_shareholders] (
    [RowKey] TEXT NOT NULL CONSTRAINT [PK_lixinger_cn_fund_shareholders] PRIMARY KEY,
    [StockCode] TEXT NULL,
    [DataDate] TEXT NULL,
    [date] TEXT NULL,
    [holdings] INTEGER NULL,
    [marketCap] INTEGER NULL,
    [netValueRatio] REAL NULL,
    [marketCapRank] INTEGER NULL,
    [fundCode] TEXT NULL,
    [name] TEXT NULL,
    [outstandingSharesA] INTEGER NULL,
    [proportionOfOutstandingSharesA] REAL NULL,
    [PayloadJson] TEXT NOT NULL DEFAULT '{}',
    [SyncedAtUtc] TEXT NOT NULL
);

CREATE INDEX IF NOT EXISTS [IX_lixinger_cn_fund_shareholders_StockCode] ON [lixinger_cn_fund_shareholders] ([StockCode]);
CREATE INDEX IF NOT EXISTS [IX_lixinger_cn_fund_shareholders_DataDate] ON [lixinger_cn_fund_shareholders] ([DataDate]);
