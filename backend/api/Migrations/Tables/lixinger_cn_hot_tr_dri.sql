CREATE TABLE IF NOT EXISTS [lixinger_cn_hot_tr_dri] (
    [RowKey] TEXT NOT NULL CONSTRAINT [PK_lixinger_cn_hot_tr_dri] PRIMARY KEY,
    [StockCode] TEXT NULL,
    [DataDate] TEXT NULL,
    [cagr_p_r_fs] REAL NULL,
    [p_r_fs] REAL NULL,
    [last_data_date] TEXT NULL,
    [period_date] TEXT NULL,
    [cagr_p_r_y3] REAL NULL,
    [PayloadJson] TEXT NOT NULL DEFAULT '{}',
    [SyncedAtUtc] TEXT NOT NULL
);

CREATE INDEX IF NOT EXISTS [IX_lixinger_cn_hot_tr_dri_StockCode] ON [lixinger_cn_hot_tr_dri] ([StockCode]);
CREATE INDEX IF NOT EXISTS [IX_lixinger_cn_hot_tr_dri_DataDate] ON [lixinger_cn_hot_tr_dri] ([DataDate]);
