CREATE TABLE IF NOT EXISTS [fut_adjfactor] (
    [RowKey] TEXT NOT NULL CONSTRAINT [PK_fut_adjfactor] PRIMARY KEY,
    [StockCode] TEXT NULL,
    [DataDate] TEXT NULL,
    [exchange] TEXT NULL,
    [adj_factor] REAL NULL,
    [PayloadJson] TEXT NOT NULL DEFAULT '{}',
    [SyncedAtUtc] TEXT NOT NULL
);

CREATE INDEX IF NOT EXISTS [IX_fut_adjfactor_StockCode] ON [fut_adjfactor] ([StockCode]);
CREATE INDEX IF NOT EXISTS [IX_fut_adjfactor_DataDate] ON [fut_adjfactor] ([DataDate]);
