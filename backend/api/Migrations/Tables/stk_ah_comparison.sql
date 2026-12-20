CREATE TABLE IF NOT EXISTS [stk_ah_comparison] (
    [RowKey] TEXT NOT NULL CONSTRAINT [PK_stk_ah_comparison] PRIMARY KEY,
    [StockCode] TEXT NULL,
    [DataDate] TEXT NULL,
    [hk_code] TEXT NULL,
    [hk_name] TEXT NULL,
    [hk_pct_chg] REAL NULL,
    [hk_close] REAL NULL,
    [name] TEXT NULL,
    [close] REAL NULL,
    [pct_chg] REAL NULL,
    [ah_comparison] REAL NULL,
    [ah_premium] REAL NULL,
    [PayloadJson] TEXT NOT NULL DEFAULT '{}',
    [SyncedAtUtc] TEXT NOT NULL
);

CREATE INDEX IF NOT EXISTS [IX_stk_ah_comparison_StockCode] ON [stk_ah_comparison] ([StockCode]);
CREATE INDEX IF NOT EXISTS [IX_stk_ah_comparison_DataDate] ON [stk_ah_comparison] ([DataDate]);
