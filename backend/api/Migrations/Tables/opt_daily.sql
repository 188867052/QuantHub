CREATE TABLE IF NOT EXISTS [opt_daily] (
    [RowKey] TEXT NOT NULL CONSTRAINT [PK_opt_daily] PRIMARY KEY,
    [StockCode] TEXT NULL,
    [DataDate] TEXT NULL,
    [exchange] TEXT NULL,
    [pre_settle] REAL NULL,
    [pre_close] REAL NULL,
    [open] REAL NULL,
    [high] REAL NULL,
    [low] REAL NULL,
    [close] REAL NULL,
    [settle] REAL NULL,
    [vol] REAL NULL,
    [amount] REAL NULL,
    [oi] REAL NULL,
    [PayloadJson] TEXT NOT NULL DEFAULT '{}',
    [SyncedAtUtc] TEXT NOT NULL
);

CREATE INDEX IF NOT EXISTS [IX_opt_daily_StockCode] ON [opt_daily] ([StockCode]);
CREATE INDEX IF NOT EXISTS [IX_opt_daily_DataDate] ON [opt_daily] ([DataDate]);
