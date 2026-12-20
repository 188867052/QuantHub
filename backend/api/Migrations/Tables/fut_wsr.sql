CREATE TABLE IF NOT EXISTS [fut_wsr] (
    [RowKey] TEXT NOT NULL CONSTRAINT [PK_fut_wsr] PRIMARY KEY,
    [StockCode] TEXT NULL,
    [DataDate] TEXT NULL,
    [symbol] TEXT NULL,
    [fut_name] TEXT NULL,
    [warehouse] TEXT NULL,
    [wh_id] TEXT NULL,
    [pre_vol] INTEGER NULL,
    [vol] INTEGER NULL,
    [vol_chg] INTEGER NULL,
    [area] TEXT NULL,
    [year] TEXT NULL,
    [grade] TEXT NULL,
    [brand] TEXT NULL,
    [place] TEXT NULL,
    [pd] INTEGER NULL,
    [is_ct] TEXT NULL,
    [unit] TEXT NULL,
    [exchange] TEXT NULL,
    [fore_vol] TEXT NULL,
    [PayloadJson] TEXT NOT NULL DEFAULT '{}',
    [SyncedAtUtc] TEXT NOT NULL
);

CREATE INDEX IF NOT EXISTS [IX_fut_wsr_StockCode] ON [fut_wsr] ([StockCode]);
CREATE INDEX IF NOT EXISTS [IX_fut_wsr_DataDate] ON [fut_wsr] ([DataDate]);
