CREATE TABLE IF NOT EXISTS [fut_trade_cal] (
    [RowKey] TEXT NOT NULL CONSTRAINT [PK_fut_trade_cal] PRIMARY KEY,
    [StockCode] TEXT NULL,
    [DataDate] TEXT NULL,
    [exchange] TEXT NULL,
    [cal_date] TEXT NULL,
    [is_open] INTEGER NULL,
    [pretrade_date] TEXT NULL,
    [PayloadJson] TEXT NOT NULL DEFAULT '{}',
    [SyncedAtUtc] TEXT NOT NULL
);

CREATE INDEX IF NOT EXISTS [IX_fut_trade_cal_StockCode] ON [fut_trade_cal] ([StockCode]);
CREATE INDEX IF NOT EXISTS [IX_fut_trade_cal_DataDate] ON [fut_trade_cal] ([DataDate]);
