CREATE TABLE IF NOT EXISTS [fx_midrate] (
    [RowKey] TEXT NOT NULL CONSTRAINT [PK_fx_midrate] PRIMARY KEY,
    [StockCode] TEXT NULL,
    [DataDate] TEXT NULL,
    [mid_rate] REAL NULL,
    [PayloadJson] TEXT NOT NULL DEFAULT '{}',
    [SyncedAtUtc] TEXT NOT NULL
);

CREATE INDEX IF NOT EXISTS [IX_fx_midrate_StockCode] ON [fx_midrate] ([StockCode]);
CREATE INDEX IF NOT EXISTS [IX_fx_midrate_DataDate] ON [fx_midrate] ([DataDate]);
