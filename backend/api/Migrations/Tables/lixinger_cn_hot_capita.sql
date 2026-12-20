CREATE TABLE IF NOT EXISTS [lixinger_cn_hot_capita] (
    [RowKey] TEXT NOT NULL CONSTRAINT [PK_lixinger_cn_hot_capita] PRIMARY KEY,
    [StockCode] TEXT NULL,
    [DataDate] TEXT NULL,
    [last_data_date] TEXT NULL,
    [stn] INTEGER NULL,
    [stn_mc_pc] INTEGER NULL,
    [stn_toi_pc] REAL NULL,
    [stn_np_pc] REAL NULL,
    [stn_ncffoa_pc] INTEGER NULL,
    [stn_s_pc] REAL NULL,
    [PayloadJson] TEXT NOT NULL DEFAULT '{}',
    [SyncedAtUtc] TEXT NOT NULL
);

CREATE INDEX IF NOT EXISTS [IX_lixinger_cn_hot_capita_StockCode] ON [lixinger_cn_hot_capita] ([StockCode]);
CREATE INDEX IF NOT EXISTS [IX_lixinger_cn_hot_capita_DataDate] ON [lixinger_cn_hot_capita] ([DataDate]);
