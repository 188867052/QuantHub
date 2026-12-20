CREATE TABLE IF NOT EXISTS [lixinger_cn_market_data_mutual_market] (
    [RowKey] TEXT NOT NULL CONSTRAINT [PK_lixinger_cn_market_data_mutual_market] PRIMARY KEY,
    [StockCode] TEXT NULL,
    [DataDate] TEXT NULL,
    [date] TEXT NULL,
    [mutualMarketType] TEXT NULL,
    [exchange] TEXT NULL,
    [currency] TEXT NULL,
    [totalTurnover] INTEGER NULL,
    [totalTradeCount] INTEGER NULL,
    [netBuyAmount] TEXT NULL,
    [dailyTopTenList] TEXT NULL,
    [PayloadJson] TEXT NOT NULL DEFAULT '{}',
    [SyncedAtUtc] TEXT NOT NULL
);

CREATE INDEX IF NOT EXISTS [IX_lixinger_cn_market_data_mutual_market_StockCode] ON [lixinger_cn_market_data_mutual_market] ([StockCode]);
CREATE INDEX IF NOT EXISTS [IX_lixinger_cn_market_data_mutual_market_DataDate] ON [lixinger_cn_market_data_mutual_market] ([DataDate]);
