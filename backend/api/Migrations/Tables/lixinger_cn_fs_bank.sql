CREATE TABLE IF NOT EXISTS [lixinger_cn_fs_bank] (
    [RowKey] TEXT NOT NULL CONSTRAINT [PK_lixinger_cn_fs_bank] PRIMARY KEY,
    [StockCode] TEXT NULL,
    [DataDate] TEXT NULL,
    [date] TEXT NULL,
    [reportDate] TEXT NULL,
    [reportType] TEXT NULL,
    [currency] TEXT NULL,
    [PayloadJson] TEXT NOT NULL DEFAULT '{}',
    [SyncedAtUtc] TEXT NOT NULL
);

CREATE INDEX IF NOT EXISTS [IX_lixinger_cn_fs_bank_StockCode] ON [lixinger_cn_fs_bank] ([StockCode]);
CREATE INDEX IF NOT EXISTS [IX_lixinger_cn_fs_bank_DataDate] ON [lixinger_cn_fs_bank] ([DataDate]);
