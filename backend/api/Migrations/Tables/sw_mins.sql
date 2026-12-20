CREATE TABLE IF NOT EXISTS [sw_mins] (
    [RowKey] TEXT NOT NULL CONSTRAINT [PK_sw_mins] PRIMARY KEY,
    [StockCode] TEXT NULL,
    [DataDate] TEXT NULL,
    [trade_time] TEXT NULL,
    [open] REAL NULL,
    [close] REAL NULL,
    [high] REAL NULL,
    [low] REAL NULL,
    [amount] REAL NULL,
    [vol] REAL NULL,
    [PayloadJson] TEXT NOT NULL DEFAULT '{}',
    [SyncedAtUtc] TEXT NOT NULL
);

CREATE INDEX IF NOT EXISTS [IX_sw_mins_StockCode] ON [sw_mins] ([StockCode]);
CREATE INDEX IF NOT EXISTS [IX_sw_mins_DataDate] ON [sw_mins] ([DataDate]);
