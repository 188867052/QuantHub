CREATE TABLE IF NOT EXISTS [repo_daily] (
    [RowKey] TEXT NOT NULL CONSTRAINT [PK_repo_daily] PRIMARY KEY,
    [StockCode] TEXT NULL,
    [DataDate] TEXT NULL,
    [repo_maturity] TEXT NULL,
    [pre_close] REAL NULL,
    [open] REAL NULL,
    [high] REAL NULL,
    [low] REAL NULL,
    [close] REAL NULL,
    [weight] REAL NULL,
    [weight_r] REAL NULL,
    [amount] REAL NULL,
    [num] INTEGER NULL,
    [PayloadJson] TEXT NOT NULL DEFAULT '{}',
    [SyncedAtUtc] TEXT NOT NULL
);

CREATE INDEX IF NOT EXISTS [IX_repo_daily_StockCode] ON [repo_daily] ([StockCode]);
CREATE INDEX IF NOT EXISTS [IX_repo_daily_DataDate] ON [repo_daily] ([DataDate]);
