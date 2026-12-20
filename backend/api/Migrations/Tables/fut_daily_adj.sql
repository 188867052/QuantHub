CREATE TABLE IF NOT EXISTS [fut_daily_adj] (
    [RowKey] TEXT NOT NULL CONSTRAINT [PK_fut_daily_adj] PRIMARY KEY,
    [StockCode] TEXT NULL,
    [DataDate] TEXT NULL,
    [pre_close] REAL NULL,
    [pre_settle] REAL NULL,
    [open] REAL NULL,
    [high] REAL NULL,
    [low] REAL NULL,
    [close] REAL NULL,
    [settle] REAL NULL,
    [change1] REAL NULL,
    [change2] REAL NULL,
    [vol] REAL NULL,
    [amount] REAL NULL,
    [oi] REAL NULL,
    [oi_chg] REAL NULL,
    [delv_settle] REAL NULL,
    [exchange] TEXT NULL,
    [PayloadJson] TEXT NOT NULL DEFAULT '{}',
    [SyncedAtUtc] TEXT NOT NULL
);

CREATE INDEX IF NOT EXISTS [IX_fut_daily_adj_StockCode] ON [fut_daily_adj] ([StockCode]);
CREATE INDEX IF NOT EXISTS [IX_fut_daily_adj_DataDate] ON [fut_daily_adj] ([DataDate]);
