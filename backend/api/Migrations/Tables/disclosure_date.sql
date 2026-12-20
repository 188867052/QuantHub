CREATE TABLE IF NOT EXISTS [disclosure_date] (
    [RowKey] TEXT NOT NULL CONSTRAINT [PK_disclosure_date] PRIMARY KEY,
    [StockCode] TEXT NULL,
    [DataDate] TEXT NULL,
    [ann_date] TEXT NULL,
    [end_date] TEXT NULL,
    [pre_date] TEXT NULL,
    [actual_date] TEXT NULL,
    [modify_date] TEXT NULL,
    [PayloadJson] TEXT NOT NULL DEFAULT '{}',
    [SyncedAtUtc] TEXT NOT NULL
);

CREATE INDEX IF NOT EXISTS [IX_disclosure_date_StockCode] ON [disclosure_date] ([StockCode]);
CREATE INDEX IF NOT EXISTS [IX_disclosure_date_DataDate] ON [disclosure_date] ([DataDate]);
