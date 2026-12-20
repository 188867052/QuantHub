CREATE TABLE IF NOT EXISTS [factor_value] (
    [RowKey] TEXT NOT NULL CONSTRAINT [PK_factor_value] PRIMARY KEY,
    [StockCode] TEXT NULL,
    [DataDate] TEXT NULL,
    [factor_name] TEXT NULL,
    [factor_value] REAL NULL,
    [PayloadJson] TEXT NOT NULL DEFAULT '{}',
    [SyncedAtUtc] TEXT NOT NULL
);

CREATE INDEX IF NOT EXISTS [IX_factor_value_StockCode] ON [factor_value] ([StockCode]);
CREATE INDEX IF NOT EXISTS [IX_factor_value_DataDate] ON [factor_value] ([DataDate]);
