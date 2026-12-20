CREATE TABLE IF NOT EXISTS [us_basic] (
    [RowKey] TEXT NOT NULL CONSTRAINT [PK_us_basic] PRIMARY KEY,
    [StockCode] TEXT NULL,
    [DataDate] TEXT NULL,
    [name] TEXT NULL,
    [enname] TEXT NULL,
    [classify] TEXT NULL,
    [list_status] TEXT NULL,
    [list_date] TEXT NULL,
    [delist_date] TEXT NULL,
    [exchange] TEXT NULL,
    [PayloadJson] TEXT NOT NULL DEFAULT '{}',
    [SyncedAtUtc] TEXT NOT NULL
);

CREATE INDEX IF NOT EXISTS [IX_us_basic_StockCode] ON [us_basic] ([StockCode]);
CREATE INDEX IF NOT EXISTS [IX_us_basic_DataDate] ON [us_basic] ([DataDate]);
