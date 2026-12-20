CREATE TABLE IF NOT EXISTS [ths_index] (
    [RowKey] TEXT NOT NULL CONSTRAINT [PK_ths_index] PRIMARY KEY,
    [StockCode] TEXT NULL,
    [DataDate] TEXT NULL,
    [name] TEXT NULL,
    [count] INTEGER NULL,
    [exchange] TEXT NULL,
    [list_date] TEXT NULL,
    [type] TEXT NULL,
    [PayloadJson] TEXT NOT NULL DEFAULT '{}',
    [SyncedAtUtc] TEXT NOT NULL
);

CREATE INDEX IF NOT EXISTS [IX_ths_index_StockCode] ON [ths_index] ([StockCode]);
CREATE INDEX IF NOT EXISTS [IX_ths_index_DataDate] ON [ths_index] ([DataDate]);
