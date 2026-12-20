CREATE TABLE IF NOT EXISTS [stk_account] (
    [RowKey] TEXT NOT NULL CONSTRAINT [PK_stk_account] PRIMARY KEY,
    [StockCode] TEXT NULL,
    [DataDate] TEXT NULL,
    [weekly_new] REAL NULL,
    [total] REAL NULL,
    [weekly_hold] REAL NULL,
    [weekly_trade] REAL NULL,
    [PayloadJson] TEXT NOT NULL DEFAULT '{}',
    [SyncedAtUtc] TEXT NOT NULL
);

CREATE INDEX IF NOT EXISTS [IX_stk_account_StockCode] ON [stk_account] ([StockCode]);
CREATE INDEX IF NOT EXISTS [IX_stk_account_DataDate] ON [stk_account] ([DataDate]);
