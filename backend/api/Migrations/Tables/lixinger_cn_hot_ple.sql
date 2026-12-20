CREATE TABLE IF NOT EXISTS [lixinger_cn_hot_ple] (
    [RowKey] TEXT NOT NULL CONSTRAINT [PK_lixinger_cn_hot_ple] PRIMARY KEY,
    [StockCode] TEXT NULL,
    [DataDate] TEXT NULL,
    [ps_sc_r] INTEGER NULL,
    [pc] INTEGER NULL,
    [ps] INTEGER NULL,
    [ps_mc] INTEGER NULL,
    [ps_shbt10sh_r] INTEGER NULL,
    [PayloadJson] TEXT NOT NULL DEFAULT '{}',
    [SyncedAtUtc] TEXT NOT NULL
);

CREATE INDEX IF NOT EXISTS [IX_lixinger_cn_hot_ple_StockCode] ON [lixinger_cn_hot_ple] ([StockCode]);
CREATE INDEX IF NOT EXISTS [IX_lixinger_cn_hot_ple_DataDate] ON [lixinger_cn_hot_ple] ([DataDate]);
