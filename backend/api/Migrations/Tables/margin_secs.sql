CREATE TABLE IF NOT EXISTS [margin_secs] (
    [RowKey] TEXT NOT NULL CONSTRAINT [PK_margin_secs] PRIMARY KEY,
    [StockCode] TEXT NULL,
    [DataDate] TEXT NULL,
    [name] TEXT NULL,
    [exchange] TEXT NULL,
    [PayloadJson] TEXT NOT NULL DEFAULT '{}',
    [SyncedAtUtc] TEXT NOT NULL
);

CREATE INDEX IF NOT EXISTS [IX_margin_secs_StockCode] ON [margin_secs] ([StockCode]);
CREATE INDEX IF NOT EXISTS [IX_margin_secs_DataDate] ON [margin_secs] ([DataDate]);
