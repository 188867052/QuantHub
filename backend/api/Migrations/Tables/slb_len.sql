CREATE TABLE IF NOT EXISTS [slb_len] (
    [RowKey] TEXT NOT NULL CONSTRAINT [PK_slb_len] PRIMARY KEY,
    [StockCode] TEXT NULL,
    [DataDate] TEXT NULL,
    [ob] REAL NULL,
    [auc_amount] REAL NULL,
    [repo_amount] REAL NULL,
    [repay_amount] REAL NULL,
    [cb] REAL NULL,
    [PayloadJson] TEXT NOT NULL DEFAULT '{}',
    [SyncedAtUtc] TEXT NOT NULL
);

CREATE INDEX IF NOT EXISTS [IX_slb_len_StockCode] ON [slb_len] ([StockCode]);
CREATE INDEX IF NOT EXISTS [IX_slb_len_DataDate] ON [slb_len] ([DataDate]);
