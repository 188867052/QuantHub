CREATE TABLE IF NOT EXISTS [lixinger_cn_dividend] (
    [RowKey] TEXT NOT NULL CONSTRAINT [PK_lixinger_cn_dividend] PRIMARY KEY,
    [StockCode] TEXT NULL,
    [DataDate] TEXT NULL,
    [date] TEXT NULL,
    [fsEndDate] TEXT NULL,
    [currency] TEXT NULL,
    [registerDate] TEXT NULL,
    [exDate] TEXT NULL,
    [paymentDate] TEXT NULL,
    [bonusSharesFromProfit] INTEGER NULL,
    [bonusSharesFromCapitalReserve] INTEGER NULL,
    [dividend] REAL NULL,
    [dividendAmount] INTEGER NULL,
    [marketDividendAmount] INTEGER NULL,
    [PayloadJson] TEXT NOT NULL DEFAULT '{}',
    [SyncedAtUtc] TEXT NOT NULL
);

CREATE INDEX IF NOT EXISTS [IX_lixinger_cn_dividend_StockCode] ON [lixinger_cn_dividend] ([StockCode]);
CREATE INDEX IF NOT EXISTS [IX_lixinger_cn_dividend_DataDate] ON [lixinger_cn_dividend] ([DataDate]);
