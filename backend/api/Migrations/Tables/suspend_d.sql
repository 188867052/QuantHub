CREATE TABLE IF NOT EXISTS [suspend_d] (
    [RowKey] TEXT NOT NULL CONSTRAINT [PK_suspend_d] PRIMARY KEY,
    [StockCode] TEXT NULL,
    [DataDate] TEXT NULL,
    [suspend_timing] TEXT NULL,
    [suspend_type] TEXT NULL,
    [PayloadJson] TEXT NOT NULL DEFAULT '{}',
    [SyncedAtUtc] TEXT NOT NULL
);

CREATE INDEX IF NOT EXISTS [IX_suspend_d_StockCode] ON [suspend_d] ([StockCode]);
CREATE INDEX IF NOT EXISTS [IX_suspend_d_DataDate] ON [suspend_d] ([DataDate]);
