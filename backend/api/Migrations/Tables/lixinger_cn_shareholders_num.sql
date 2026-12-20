CREATE TABLE IF NOT EXISTS [lixinger_cn_shareholders_num] (
    [RowKey] TEXT NOT NULL CONSTRAINT [PK_lixinger_cn_shareholders_num] PRIMARY KEY,
    [StockCode] TEXT NULL,
    [DataDate] TEXT NULL,
    [date] TEXT NULL,
    [num] INTEGER NULL,
    [total] INTEGER NULL,
    [shareholdersNumberChangeRate] REAL NULL,
    [spc] REAL NULL,
    [PayloadJson] TEXT NOT NULL DEFAULT '{}',
    [SyncedAtUtc] TEXT NOT NULL
);

CREATE INDEX IF NOT EXISTS [IX_lixinger_cn_shareholders_num_StockCode] ON [lixinger_cn_shareholders_num] ([StockCode]);
CREATE INDEX IF NOT EXISTS [IX_lixinger_cn_shareholders_num_DataDate] ON [lixinger_cn_shareholders_num] ([DataDate]);
