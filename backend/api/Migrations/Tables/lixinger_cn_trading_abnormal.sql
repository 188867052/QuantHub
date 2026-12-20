CREATE TABLE IF NOT EXISTS [lixinger_cn_trading_abnormal] (
    [RowKey] TEXT NOT NULL CONSTRAINT [PK_lixinger_cn_trading_abnormal] PRIMARY KEY,
    [StockCode] TEXT NULL,
    [DataDate] TEXT NULL,
    [date] TEXT NULL,
    [reasonForDisclosure] TEXT NULL,
    [totalPurchaseAmount] REAL NULL,
    [institutionBuyAmount] REAL NULL,
    [totalSellAmount] REAL NULL,
    [institutionSellAmount] REAL NULL,
    [institutionBuyCount] INTEGER NULL,
    [institutionSellCount] INTEGER NULL,
    [totalNetPurchaseAmount] REAL NULL,
    [institutionNetPurchaseAmount] REAL NULL,
    [buyList] TEXT NULL,
    [sellList] TEXT NULL,
    [PayloadJson] TEXT NOT NULL DEFAULT '{}',
    [SyncedAtUtc] TEXT NOT NULL
);

CREATE INDEX IF NOT EXISTS [IX_lixinger_cn_trading_abnormal_StockCode] ON [lixinger_cn_trading_abnormal] ([StockCode]);
CREATE INDEX IF NOT EXISTS [IX_lixinger_cn_trading_abnormal_DataDate] ON [lixinger_cn_trading_abnormal] ([DataDate]);
