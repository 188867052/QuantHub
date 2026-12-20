CREATE TABLE IF NOT EXISTS [lixinger_cn_major_shareholders_shares_change] (
    [RowKey] TEXT NOT NULL CONSTRAINT [PK_lixinger_cn_major_shareholders_shares_change] PRIMARY KEY,
    [StockCode] TEXT NULL,
    [DataDate] TEXT NULL,
    [shareholderName] TEXT NULL,
    [date] TEXT NULL,
    [changeQuantity] INTEGER NULL,
    [sharesChangeRatio] REAL NULL,
    [priceFloor] REAL NULL,
    [priceCeiling] REAL NULL,
    [sharesChangeAmount] REAL NULL,
    [avgPrice] REAL NULL,
    [PayloadJson] TEXT NOT NULL DEFAULT '{}',
    [SyncedAtUtc] TEXT NOT NULL
);

CREATE INDEX IF NOT EXISTS [IX_lixinger_cn_major_shareholders_shares_change_StockCode] ON [lixinger_cn_major_shareholders_shares_change] ([StockCode]);
CREATE INDEX IF NOT EXISTS [IX_lixinger_cn_major_shareholders_shares_change_DataDate] ON [lixinger_cn_major_shareholders_shares_change] ([DataDate]);
