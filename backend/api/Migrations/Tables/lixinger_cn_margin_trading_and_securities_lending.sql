CREATE TABLE IF NOT EXISTS [lixinger_cn_margin_trading_and_securities_lending] (
    [RowKey] TEXT NOT NULL CONSTRAINT [PK_lixinger_cn_margin_trading_and_securities_lending] PRIMARY KEY,
    [StockCode] TEXT NULL,
    [DataDate] TEXT NULL,
    [date] TEXT NULL,
    [financingPurchaseAmount] INTEGER NULL,
    [financingBalance] INTEGER NULL,
    [securitiesSellVolume] INTEGER NULL,
    [securitiesMargin] INTEGER NULL,
    [securitiesBalance] INTEGER NULL,
    [financingSecuritiesBalance] INTEGER NULL,
    [securitiesSellAmount] INTEGER NULL,
    [securitiesRepaymentAmount] INTEGER NULL,
    [financingRepaymentAmount] INTEGER NULL,
    [financingNetPurchaseAmount] INTEGER NULL,
    [securitiesNetSellAmount] INTEGER NULL,
    [PayloadJson] TEXT NOT NULL DEFAULT '{}',
    [SyncedAtUtc] TEXT NOT NULL
);

CREATE INDEX IF NOT EXISTS [IX_lixinger_cn_margin_trading_and_securities_lending_StockCode] ON [lixinger_cn_margin_trading_and_securities_lending] ([StockCode]);
CREATE INDEX IF NOT EXISTS [IX_lixinger_cn_margin_trading_and_securities_lending_DataDate] ON [lixinger_cn_margin_trading_and_securities_lending] ([DataDate]);
