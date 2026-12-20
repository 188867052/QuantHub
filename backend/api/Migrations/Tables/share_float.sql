CREATE TABLE IF NOT EXISTS [share_float] (
    [RowKey] TEXT NOT NULL CONSTRAINT [PK_share_float] PRIMARY KEY,
    [StockCode] TEXT NULL,
    [DataDate] TEXT NULL,
    [ann_date] TEXT NULL,
    [float_date] TEXT NULL,
    [float_share] REAL NULL,
    [float_ratio] REAL NULL,
    [holder_name] TEXT NULL,
    [share_type] TEXT NULL,
    [PayloadJson] TEXT NOT NULL DEFAULT '{}',
    [SyncedAtUtc] TEXT NOT NULL
);

CREATE INDEX IF NOT EXISTS [IX_share_float_StockCode] ON [share_float] ([StockCode]);
CREATE INDEX IF NOT EXISTS [IX_share_float_DataDate] ON [share_float] ([DataDate]);
