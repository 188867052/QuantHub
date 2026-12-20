CREATE TABLE IF NOT EXISTS [shibor_quote] (
    [RowKey] TEXT NOT NULL CONSTRAINT [PK_shibor_quote] PRIMARY KEY,
    [StockCode] TEXT NULL,
    [DataDate] TEXT NULL,
    [bank] TEXT NULL,
    [on_b] REAL NULL,
    [on_a] REAL NULL,
    [PayloadJson] TEXT NOT NULL DEFAULT '{}',
    [SyncedAtUtc] TEXT NOT NULL
);

CREATE INDEX IF NOT EXISTS [IX_shibor_quote_StockCode] ON [shibor_quote] ([StockCode]);
CREATE INDEX IF NOT EXISTS [IX_shibor_quote_DataDate] ON [shibor_quote] ([DataDate]);
