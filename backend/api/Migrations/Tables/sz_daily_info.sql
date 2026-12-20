CREATE TABLE IF NOT EXISTS [sz_daily_info] (
    [RowKey] TEXT NOT NULL CONSTRAINT [PK_sz_daily_info] PRIMARY KEY,
    [StockCode] TEXT NULL,
    [DataDate] TEXT NULL,
    [count] INTEGER NULL,
    [amount] REAL NULL,
    [vol] INTEGER NULL,
    [total_share] REAL NULL,
    [total_mv] REAL NULL,
    [float_share] REAL NULL,
    [float_mv] REAL NULL,
    [PayloadJson] TEXT NOT NULL DEFAULT '{}',
    [SyncedAtUtc] TEXT NOT NULL
);

CREATE INDEX IF NOT EXISTS [IX_sz_daily_info_StockCode] ON [sz_daily_info] ([StockCode]);
CREATE INDEX IF NOT EXISTS [IX_sz_daily_info_DataDate] ON [sz_daily_info] ([DataDate]);
