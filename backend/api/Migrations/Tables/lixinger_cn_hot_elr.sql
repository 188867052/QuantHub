CREATE TABLE IF NOT EXISTS [lixinger_cn_hot_elr] (
    [RowKey] TEXT NOT NULL CONSTRAINT [PK_lixinger_cn_hot_elr] PRIMARY KEY,
    [StockCode] TEXT NULL,
    [DataDate] TEXT NULL,
    [elr_s_y1] INTEGER NULL,
    [elr_s_cap_r_y1] INTEGER NULL,
    [elr_mc_y1] INTEGER NULL,
    [PayloadJson] TEXT NOT NULL DEFAULT '{}',
    [SyncedAtUtc] TEXT NOT NULL
);

CREATE INDEX IF NOT EXISTS [IX_lixinger_cn_hot_elr_StockCode] ON [lixinger_cn_hot_elr] ([StockCode]);
CREATE INDEX IF NOT EXISTS [IX_lixinger_cn_hot_elr_DataDate] ON [lixinger_cn_hot_elr] ([DataDate]);
