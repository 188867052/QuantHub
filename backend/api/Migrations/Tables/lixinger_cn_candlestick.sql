CREATE TABLE IF NOT EXISTS [lixinger_cn_candlestick] (
    [RowKey] TEXT NOT NULL CONSTRAINT [PK_lixinger_cn_candlestick] PRIMARY KEY,
    [StockCode] TEXT NULL,
    [DataDate] TEXT NULL,
    [date] TEXT NULL,
    [open] REAL NULL,
    [close] REAL NULL,
    [high] REAL NULL,
    [low] REAL NULL,
    [volume] INTEGER NULL,
    [amount] INTEGER NULL,
    [change] REAL NULL,
    [to_r] REAL NULL,
    [PayloadJson] TEXT NOT NULL DEFAULT '{}',
    [SyncedAtUtc] TEXT NOT NULL
);

CREATE INDEX IF NOT EXISTS [IX_lixinger_cn_candlestick_StockCode] ON [lixinger_cn_candlestick] ([StockCode]);
CREATE INDEX IF NOT EXISTS [IX_lixinger_cn_candlestick_DataDate] ON [lixinger_cn_candlestick] ([DataDate]);
