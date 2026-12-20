CREATE TABLE IF NOT EXISTS [sw_daily] (
    [RowKey] TEXT NOT NULL CONSTRAINT [PK_sw_daily] PRIMARY KEY,
    [StockCode] TEXT NULL,
    [DataDate] TEXT NULL,
    [name] TEXT NULL,
    [open] REAL NULL,
    [low] REAL NULL,
    [high] REAL NULL,
    [close] REAL NULL,
    [change] REAL NULL,
    [pct_change] REAL NULL,
    [vol] REAL NULL,
    [amount] REAL NULL,
    [pe] REAL NULL,
    [pb] REAL NULL,
    [float_mv] REAL NULL,
    [total_mv] REAL NULL,
    [PayloadJson] TEXT NOT NULL DEFAULT '{}',
    [SyncedAtUtc] TEXT NOT NULL
);

CREATE INDEX IF NOT EXISTS [IX_sw_daily_StockCode] ON [sw_daily] ([StockCode]);
CREATE INDEX IF NOT EXISTS [IX_sw_daily_DataDate] ON [sw_daily] ([DataDate]);
