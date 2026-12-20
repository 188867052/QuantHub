CREATE TABLE IF NOT EXISTS [stk_week_month_adj] (
    [RowKey] TEXT NOT NULL CONSTRAINT [PK_stk_week_month_adj] PRIMARY KEY,
    [StockCode] TEXT NULL,
    [DataDate] TEXT NULL,
    [end_date] TEXT NULL,
    [freq] TEXT NULL,
    [open] REAL NULL,
    [high] REAL NULL,
    [low] REAL NULL,
    [close] REAL NULL,
    [pre_close] REAL NULL,
    [open_qfq] REAL NULL,
    [high_qfq] REAL NULL,
    [low_qfq] REAL NULL,
    [close_qfq] REAL NULL,
    [open_hfq] REAL NULL,
    [high_hfq] REAL NULL,
    [low_hfq] REAL NULL,
    [close_hfq] REAL NULL,
    [vol] REAL NULL,
    [amount] REAL NULL,
    [change] REAL NULL,
    [pct_chg] REAL NULL,
    [PayloadJson] TEXT NOT NULL DEFAULT '{}',
    [SyncedAtUtc] TEXT NOT NULL
);

CREATE INDEX IF NOT EXISTS [IX_stk_week_month_adj_StockCode] ON [stk_week_month_adj] ([StockCode]);
CREATE INDEX IF NOT EXISTS [IX_stk_week_month_adj_DataDate] ON [stk_week_month_adj] ([DataDate]);
