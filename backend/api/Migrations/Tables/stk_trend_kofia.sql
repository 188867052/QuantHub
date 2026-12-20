CREATE TABLE IF NOT EXISTS [stk_trend_kofia] (
    [RowKey] TEXT NOT NULL CONSTRAINT [PK_stk_trend_kofia] PRIMARY KEY,
    [StockCode] TEXT NULL,
    [DataDate] TEXT NULL,
    [category] TEXT NULL,
    [metric] TEXT NULL,
    [kospi] REAL NULL,
    [kosdaq] REAL NULL,
    [k_otc] REAL NULL,
    [PayloadJson] TEXT NOT NULL DEFAULT '{}',
    [SyncedAtUtc] TEXT NOT NULL
);

CREATE INDEX IF NOT EXISTS [IX_stk_trend_kofia_StockCode] ON [stk_trend_kofia] ([StockCode]);
CREATE INDEX IF NOT EXISTS [IX_stk_trend_kofia_DataDate] ON [stk_trend_kofia] ([DataDate]);
