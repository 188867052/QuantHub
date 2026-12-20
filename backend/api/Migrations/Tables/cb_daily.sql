CREATE TABLE IF NOT EXISTS [cb_daily] (
    [RowKey] TEXT NOT NULL CONSTRAINT [PK_cb_daily] PRIMARY KEY,
    [StockCode] TEXT NULL,
    [DataDate] TEXT NULL,
    [pre_close] REAL NULL,
    [open] REAL NULL,
    [high] REAL NULL,
    [low] REAL NULL,
    [close] REAL NULL,
    [change] REAL NULL,
    [pct_chg] REAL NULL,
    [vol] REAL NULL,
    [amount] REAL NULL,
    [bond_value] REAL NULL,
    [bond_over_rate] REAL NULL,
    [cb_value] REAL NULL,
    [cb_over_rate] REAL NULL,
    [PayloadJson] TEXT NOT NULL DEFAULT '{}',
    [SyncedAtUtc] TEXT NOT NULL
);

CREATE INDEX IF NOT EXISTS [IX_cb_daily_StockCode] ON [cb_daily] ([StockCode]);
CREATE INDEX IF NOT EXISTS [IX_cb_daily_DataDate] ON [cb_daily] ([DataDate]);
