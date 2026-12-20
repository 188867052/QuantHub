CREATE TABLE IF NOT EXISTS [ths_daily] (
    [RowKey] TEXT NOT NULL CONSTRAINT [PK_ths_daily] PRIMARY KEY,
    [StockCode] TEXT NULL,
    [DataDate] TEXT NULL,
    [close] REAL NULL,
    [open] REAL NULL,
    [high] REAL NULL,
    [low] REAL NULL,
    [pre_close] REAL NULL,
    [avg_price] REAL NULL,
    [change] REAL NULL,
    [pct_change] REAL NULL,
    [vol] REAL NULL,
    [turnover_rate] REAL NULL,
    [total_mv] REAL NULL,
    [float_mv] REAL NULL,
    [PayloadJson] TEXT NOT NULL DEFAULT '{}',
    [SyncedAtUtc] TEXT NOT NULL
);

CREATE INDEX IF NOT EXISTS [IX_ths_daily_StockCode] ON [ths_daily] ([StockCode]);
CREATE INDEX IF NOT EXISTS [IX_ths_daily_DataDate] ON [ths_daily] ([DataDate]);
