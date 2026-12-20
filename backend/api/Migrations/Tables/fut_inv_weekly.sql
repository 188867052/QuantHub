CREATE TABLE IF NOT EXISTS [fut_inv_weekly] (
    [RowKey] TEXT NOT NULL CONSTRAINT [PK_fut_inv_weekly] PRIMARY KEY,
    [StockCode] TEXT NULL,
    [DataDate] TEXT NULL,
    [fut_name] TEXT NULL,
    [exchange] TEXT NULL,
    [area] TEXT NULL,
    [warehouse] TEXT NULL,
    [grade] TEXT NULL,
    [pre_total] REAL NULL,
    [pre_futures] REAL NULL,
    [cur_total] REAL NULL,
    [cur_futures] REAL NULL,
    [chg_total] REAL NULL,
    [chg_futures] REAL NULL,
    [pre_capacity] REAL NULL,
    [cur_capacity] REAL NULL,
    [chg_capacity] REAL NULL,
    [unit] TEXT NULL,
    [PayloadJson] TEXT NOT NULL DEFAULT '{}',
    [SyncedAtUtc] TEXT NOT NULL
);

CREATE INDEX IF NOT EXISTS [IX_fut_inv_weekly_StockCode] ON [fut_inv_weekly] ([StockCode]);
CREATE INDEX IF NOT EXISTS [IX_fut_inv_weekly_DataDate] ON [fut_inv_weekly] ([DataDate]);
