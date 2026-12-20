CREATE TABLE IF NOT EXISTS [shibor] (
    [RowKey] TEXT NOT NULL CONSTRAINT [PK_shibor] PRIMARY KEY,
    [StockCode] TEXT NULL,
    [DataDate] TEXT NULL,
    [on] REAL NULL,
    [PayloadJson] TEXT NOT NULL DEFAULT '{}',
    [SyncedAtUtc] TEXT NOT NULL
);

CREATE INDEX IF NOT EXISTS [IX_shibor_StockCode] ON [shibor] ([StockCode]);
CREATE INDEX IF NOT EXISTS [IX_shibor_DataDate] ON [shibor] ([DataDate]);
