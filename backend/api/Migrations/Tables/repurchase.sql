CREATE TABLE IF NOT EXISTS [repurchase] (
    [RowKey] TEXT NOT NULL CONSTRAINT [PK_repurchase] PRIMARY KEY,
    [StockCode] TEXT NULL,
    [DataDate] TEXT NULL,
    [ann_date] TEXT NULL,
    [end_date] TEXT NULL,
    [proc] TEXT NULL,
    [exp_date] TEXT NULL,
    [vol] REAL NULL,
    [amount] REAL NULL,
    [high_limit] REAL NULL,
    [low_limit] REAL NULL,
    [PayloadJson] TEXT NOT NULL DEFAULT '{}',
    [SyncedAtUtc] TEXT NOT NULL
);

CREATE INDEX IF NOT EXISTS [IX_repurchase_StockCode] ON [repurchase] ([StockCode]);
CREATE INDEX IF NOT EXISTS [IX_repurchase_DataDate] ON [repurchase] ([DataDate]);
