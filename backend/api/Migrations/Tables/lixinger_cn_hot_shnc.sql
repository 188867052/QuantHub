CREATE TABLE IF NOT EXISTS [lixinger_cn_hot_shnc] (
    [RowKey] TEXT NOT NULL CONSTRAINT [PK_lixinger_cn_hot_shnc] PRIMARY KEY,
    [StockCode] TEXT NULL,
    [DataDate] TEXT NULL,
    [shnc_rld] TEXT NULL,
    [shnc_rln] INTEGER NULL,
    [shnc_d90] REAL NULL,
    [shnc_qld] TEXT NULL,
    [shnc_qln] INTEGER NULL,
    [shnc_q1] REAL NULL,
    [shnc_q2] REAL NULL,
    [shnc_q3] REAL NULL,
    [shnc_y1] REAL NULL,
    [shnc_y2] REAL NULL,
    [PayloadJson] TEXT NOT NULL DEFAULT '{}',
    [SyncedAtUtc] TEXT NOT NULL
);

CREATE INDEX IF NOT EXISTS [IX_lixinger_cn_hot_shnc_StockCode] ON [lixinger_cn_hot_shnc] ([StockCode]);
CREATE INDEX IF NOT EXISTS [IX_lixinger_cn_hot_shnc_DataDate] ON [lixinger_cn_hot_shnc] ([DataDate]);
