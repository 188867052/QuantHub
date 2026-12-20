CREATE TABLE IF NOT EXISTS [stk_weekly_monthly] (
    [RowKey] TEXT NOT NULL CONSTRAINT [PK_stk_weekly_monthly] PRIMARY KEY,
    [StockCode] TEXT NULL,
    [DataDate] TEXT NULL,
    [end_date] TEXT NULL,
    [freq] TEXT NULL,
    [open] REAL NULL,
    [high] REAL NULL,
    [low] REAL NULL,
    [close] REAL NULL,
    [pre_close] REAL NULL,
    [vol] REAL NULL,
    [amount] REAL NULL,
    [change] REAL NULL,
    [pct_chg] REAL NULL,
    [PayloadJson] TEXT NOT NULL DEFAULT '{}',
    [SyncedAtUtc] TEXT NOT NULL
);

CREATE INDEX IF NOT EXISTS [IX_stk_weekly_monthly_StockCode] ON [stk_weekly_monthly] ([StockCode]);
CREATE INDEX IF NOT EXISTS [IX_stk_weekly_monthly_DataDate] ON [stk_weekly_monthly] ([DataDate]);
