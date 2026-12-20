CREATE TABLE IF NOT EXISTS [lixinger_cn_volatility] (
    [RowKey] TEXT NOT NULL CONSTRAINT [PK_lixinger_cn_volatility] PRIMARY KEY,
    [StockCode] TEXT NULL,
    [DataDate] TEXT NULL,
    [date] TEXT NULL,
    [value] REAL NULL,
    [PayloadJson] TEXT NOT NULL DEFAULT '{}',
    [SyncedAtUtc] TEXT NOT NULL
);

CREATE INDEX IF NOT EXISTS [IX_lixinger_cn_volatility_StockCode] ON [lixinger_cn_volatility] ([StockCode]);
CREATE INDEX IF NOT EXISTS [IX_lixinger_cn_volatility_DataDate] ON [lixinger_cn_volatility] ([DataDate]);
