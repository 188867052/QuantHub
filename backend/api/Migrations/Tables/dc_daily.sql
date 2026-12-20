CREATE TABLE IF NOT EXISTS [dc_daily] (
    [RowKey] TEXT NOT NULL CONSTRAINT [PK_dc_daily] PRIMARY KEY,
    [StockCode] TEXT NULL,
    [DataDate] TEXT NULL,
    [close] REAL NULL,
    [open] REAL NULL,
    [high] REAL NULL,
    [low] REAL NULL,
    [change] REAL NULL,
    [pct_change] REAL NULL,
    [vol] REAL NULL,
    [amount] REAL NULL,
    [swing] REAL NULL,
    [turnover_rate] REAL NULL,
    [category] TEXT NULL,
    [PayloadJson] TEXT NOT NULL DEFAULT '{}',
    [SyncedAtUtc] TEXT NOT NULL
);

CREATE INDEX IF NOT EXISTS [IX_dc_daily_StockCode] ON [dc_daily] ([StockCode]);
CREATE INDEX IF NOT EXISTS [IX_dc_daily_DataDate] ON [dc_daily] ([DataDate]);
