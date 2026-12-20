CREATE TABLE IF NOT EXISTS [cyq_chips] (
    [RowKey] TEXT NOT NULL CONSTRAINT [PK_cyq_chips] PRIMARY KEY,
    [StockCode] TEXT NULL,
    [DataDate] TEXT NULL,
    [price] REAL NULL,
    [percent] REAL NULL,
    [PayloadJson] TEXT NOT NULL DEFAULT '{}',
    [SyncedAtUtc] TEXT NOT NULL
);

CREATE INDEX IF NOT EXISTS [IX_cyq_chips_StockCode] ON [cyq_chips] ([StockCode]);
CREATE INDEX IF NOT EXISTS [IX_cyq_chips_DataDate] ON [cyq_chips] ([DataDate]);
