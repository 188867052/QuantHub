CREATE TABLE IF NOT EXISTS [lixinger_cn_market_data_margin_trading_and_securities_lending] (
    [RowKey] TEXT NOT NULL CONSTRAINT [PK_lixinger_cn_market_data_margin_trading_and_securities_lending] PRIMARY KEY,
    [StockCode] TEXT NULL,
    [DataDate] TEXT NULL,
    [date] TEXT NULL,
    [financingPurchaseAmount] INTEGER NULL,
    [financingRepaymentAmount] TEXT NULL,
    [financingBalance] INTEGER NULL,
    [securitiesSellVolume] INTEGER NULL,
    [securitiesRepaymentVolume] TEXT NULL,
    [securitiesMargin] INTEGER NULL,
    [securitiesBalance] INTEGER NULL,
    [financingSecuritiesBalance] INTEGER NULL,
    [marginableSecuritiesMarketCap] INTEGER NULL,
    [guaranteeFundAmount] INTEGER NULL,
    [totalCollateralAmount] INTEGER NULL,
    [avgMaintenanceMarginRatio] REAL NULL,
    [PayloadJson] TEXT NOT NULL DEFAULT '{}',
    [SyncedAtUtc] TEXT NOT NULL
);

CREATE INDEX IF NOT EXISTS [IX_lixinger_cn_market_data_margin_trading_and_securities_lending_StockCode] ON [lixinger_cn_market_data_margin_trading_and_securities_lending] ([StockCode]);
CREATE INDEX IF NOT EXISTS [IX_lixinger_cn_market_data_margin_trading_and_securities_lending_DataDate] ON [lixinger_cn_market_data_margin_trading_and_securities_lending] ([DataDate]);
