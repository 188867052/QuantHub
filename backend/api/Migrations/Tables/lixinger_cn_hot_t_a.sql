CREATE TABLE IF NOT EXISTS [lixinger_cn_hot_t_a] (
    [RowKey] TEXT NOT NULL CONSTRAINT [PK_lixinger_cn_hot_t_a] PRIMARY KEY,
    [StockCode] TEXT NULL,
    [DataDate] TEXT NULL,
    [last_data_date] TEXT NULL,
    [tatnpa_last] REAL NULL,
    [tainpa_last] INTEGER NULL,
    [tatnpa_y1] REAL NULL,
    [PayloadJson] TEXT NOT NULL DEFAULT '{}',
    [SyncedAtUtc] TEXT NOT NULL
);

CREATE INDEX IF NOT EXISTS [IX_lixinger_cn_hot_t_a_StockCode] ON [lixinger_cn_hot_t_a] ([StockCode]);
CREATE INDEX IF NOT EXISTS [IX_lixinger_cn_hot_t_a_DataDate] ON [lixinger_cn_hot_t_a] ([DataDate]);
