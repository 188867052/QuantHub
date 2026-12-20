CREATE TABLE IF NOT EXISTS [libor] (
    [RowKey] TEXT NOT NULL CONSTRAINT [PK_libor] PRIMARY KEY,
    [StockCode] TEXT NULL,
    [DataDate] TEXT NULL,
    [curr_type] TEXT NULL,
    [on] REAL NULL,
    [PayloadJson] TEXT NOT NULL DEFAULT '{}',
    [SyncedAtUtc] TEXT NOT NULL
);

CREATE INDEX IF NOT EXISTS [IX_libor_StockCode] ON [libor] ([StockCode]);
CREATE INDEX IF NOT EXISTS [IX_libor_DataDate] ON [libor] ([DataDate]);
