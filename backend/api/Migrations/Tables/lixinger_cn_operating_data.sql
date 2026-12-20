CREATE TABLE IF NOT EXISTS [lixinger_cn_operating_data] (
    [RowKey] TEXT NOT NULL CONSTRAINT [PK_lixinger_cn_operating_data] PRIMARY KEY,
    [StockCode] TEXT NULL,
    [DataDate] TEXT NULL,
    [date] TEXT NULL,
    [declarationDate] TEXT NULL,
    [dataList] TEXT NULL,
    [startDate] TEXT NULL,
    [PayloadJson] TEXT NOT NULL DEFAULT '{}',
    [SyncedAtUtc] TEXT NOT NULL
);

CREATE INDEX IF NOT EXISTS [IX_lixinger_cn_operating_data_StockCode] ON [lixinger_cn_operating_data] ([StockCode]);
CREATE INDEX IF NOT EXISTS [IX_lixinger_cn_operating_data_DataDate] ON [lixinger_cn_operating_data] ([DataDate]);
