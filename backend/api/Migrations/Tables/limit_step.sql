CREATE TABLE IF NOT EXISTS [limit_step] (
    [RowKey] TEXT NOT NULL CONSTRAINT [PK_limit_step] PRIMARY KEY,
    [StockCode] TEXT NULL,
    [DataDate] TEXT NULL,
    [name] TEXT NULL,
    [nums] TEXT NULL,
    [PayloadJson] TEXT NOT NULL DEFAULT '{}',
    [SyncedAtUtc] TEXT NOT NULL
);

CREATE INDEX IF NOT EXISTS [IX_limit_step_StockCode] ON [limit_step] ([StockCode]);
CREATE INDEX IF NOT EXISTS [IX_limit_step_DataDate] ON [limit_step] ([DataDate]);
