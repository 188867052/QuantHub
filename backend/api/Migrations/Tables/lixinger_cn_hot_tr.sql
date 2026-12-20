CREATE TABLE IF NOT EXISTS [lixinger_cn_hot_tr] (
    [RowKey] TEXT NOT NULL CONSTRAINT [PK_lixinger_cn_hot_tr] PRIMARY KEY,
    [StockCode] TEXT NULL,
    [DataDate] TEXT NULL,
    [last_data_date] TEXT NULL,
    [spc] REAL NULL,
    [ta] INTEGER NULL,
    [tr_d1] REAL NULL,
    [tr_d5] REAL NULL,
    [tr_d10] REAL NULL,
    [tr_d20] REAL NULL,
    [tr_d60] REAL NULL,
    [tr_d120] REAL NULL,
    [tr_d240] REAL NULL,
    [PayloadJson] TEXT NOT NULL DEFAULT '{}',
    [SyncedAtUtc] TEXT NOT NULL
);

CREATE INDEX IF NOT EXISTS [IX_lixinger_cn_hot_tr_StockCode] ON [lixinger_cn_hot_tr] ([StockCode]);
CREATE INDEX IF NOT EXISTS [IX_lixinger_cn_hot_tr_DataDate] ON [lixinger_cn_hot_tr] ([DataDate]);
