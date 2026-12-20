CREATE TABLE IF NOT EXISTS [hibor] (
    [RowKey] TEXT NOT NULL CONSTRAINT [PK_hibor] PRIMARY KEY,
    [StockCode] TEXT NULL,
    [DataDate] TEXT NULL,
    [on] REAL NULL,
    [PayloadJson] TEXT NOT NULL DEFAULT '{}',
    [SyncedAtUtc] TEXT NOT NULL
);

CREATE INDEX IF NOT EXISTS [IX_hibor_StockCode] ON [hibor] ([StockCode]);
CREATE INDEX IF NOT EXISTS [IX_hibor_DataDate] ON [hibor] ([DataDate]);
