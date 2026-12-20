CREATE TABLE IF NOT EXISTS [daily_info] (
    [RowKey] TEXT NOT NULL CONSTRAINT [PK_daily_info] PRIMARY KEY,
    [StockCode] TEXT NULL,
    [DataDate] TEXT NULL,
    [ts_name] TEXT NULL,
    [com_count] INTEGER NULL,
    [total_share] REAL NULL,
    [float_share] REAL NULL,
    [total_mv] REAL NULL,
    [float_mv] REAL NULL,
    [amount] REAL NULL,
    [vol] REAL NULL,
    [trans_count] INTEGER NULL,
    [pe] REAL NULL,
    [tr] REAL NULL,
    [exchange] TEXT NULL,
    [PayloadJson] TEXT NOT NULL DEFAULT '{}',
    [SyncedAtUtc] TEXT NOT NULL
);

CREATE INDEX IF NOT EXISTS [IX_daily_info_StockCode] ON [daily_info] ([StockCode]);
CREATE INDEX IF NOT EXISTS [IX_daily_info_DataDate] ON [daily_info] ([DataDate]);
