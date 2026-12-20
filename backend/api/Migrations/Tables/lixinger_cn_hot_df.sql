CREATE TABLE IF NOT EXISTS [lixinger_cn_hot_df] (
    [RowKey] TEXT NOT NULL CONSTRAINT [PK_lixinger_cn_hot_df] PRIMARY KEY,
    [StockCode] TEXT NULL,
    [DataDate] TEXT NULL,
    [dfr_fs] REAL NULL,
    [da_fs] INTEGER NULL,
    [fa_fs] INTEGER NULL,
    [financingFlag] INTEGER NULL,
    [PayloadJson] TEXT NOT NULL DEFAULT '{}',
    [SyncedAtUtc] TEXT NOT NULL
);

CREATE INDEX IF NOT EXISTS [IX_lixinger_cn_hot_df_StockCode] ON [lixinger_cn_hot_df] ([StockCode]);
CREATE INDEX IF NOT EXISTS [IX_lixinger_cn_hot_df_DataDate] ON [lixinger_cn_hot_df] ([DataDate]);
