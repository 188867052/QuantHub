CREATE TABLE IF NOT EXISTS [lixinger_cn_hot_npd] (
    [RowKey] TEXT NOT NULL CONSTRAINT [PK_lixinger_cn_hot_npd] PRIMARY KEY,
    [StockCode] TEXT NULL,
    [DataDate] TEXT NULL,
    [tpr_fl] REAL NULL,
    [tnp_fl] INTEGER NULL,
    [tda_fl] INTEGER NULL,
    [last_data_date] TEXT NULL,
    [PayloadJson] TEXT NOT NULL DEFAULT '{}',
    [SyncedAtUtc] TEXT NOT NULL
);

CREATE INDEX IF NOT EXISTS [IX_lixinger_cn_hot_npd_StockCode] ON [lixinger_cn_hot_npd] ([StockCode]);
CREATE INDEX IF NOT EXISTS [IX_lixinger_cn_hot_npd_DataDate] ON [lixinger_cn_hot_npd] ([DataDate]);
