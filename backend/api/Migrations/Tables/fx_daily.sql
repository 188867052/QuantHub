CREATE TABLE IF NOT EXISTS [fx_daily] (
    [RowKey] TEXT NOT NULL CONSTRAINT [PK_fx_daily] PRIMARY KEY,
    [StockCode] TEXT NULL,
    [DataDate] TEXT NULL,
    [bid_open] REAL NULL,
    [bid_close] REAL NULL,
    [bid_high] REAL NULL,
    [bid_low] REAL NULL,
    [ask_open] REAL NULL,
    [ask_close] REAL NULL,
    [ask_high] REAL NULL,
    [ask_low] REAL NULL,
    [tick_qty] INTEGER NULL,
    [exchange] TEXT NULL,
    [PayloadJson] TEXT NOT NULL DEFAULT '{}',
    [SyncedAtUtc] TEXT NOT NULL
);

CREATE INDEX IF NOT EXISTS [IX_fx_daily_StockCode] ON [fx_daily] ([StockCode]);
CREATE INDEX IF NOT EXISTS [IX_fx_daily_DataDate] ON [fx_daily] ([DataDate]);
