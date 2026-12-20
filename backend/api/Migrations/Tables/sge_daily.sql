CREATE TABLE IF NOT EXISTS [sge_daily] (
    [RowKey] TEXT NOT NULL CONSTRAINT [PK_sge_daily] PRIMARY KEY,
    [StockCode] TEXT NULL,
    [DataDate] TEXT NULL,
    [close] REAL NULL,
    [open] REAL NULL,
    [high] REAL NULL,
    [low] REAL NULL,
    [price_avg] REAL NULL,
    [change] REAL NULL,
    [pct_change] REAL NULL,
    [vol] REAL NULL,
    [amount] REAL NULL,
    [oi] REAL NULL,
    [settle_vol] REAL NULL,
    [settle_dire] TEXT NULL,
    [PayloadJson] TEXT NOT NULL DEFAULT '{}',
    [SyncedAtUtc] TEXT NOT NULL
);

CREATE INDEX IF NOT EXISTS [IX_sge_daily_StockCode] ON [sge_daily] ([StockCode]);
CREATE INDEX IF NOT EXISTS [IX_sge_daily_DataDate] ON [sge_daily] ([DataDate]);
