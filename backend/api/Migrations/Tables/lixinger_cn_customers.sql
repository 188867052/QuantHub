CREATE TABLE IF NOT EXISTS [lixinger_cn_customers] (
    [RowKey] TEXT NOT NULL CONSTRAINT [PK_lixinger_cn_customers] PRIMARY KEY,
    [StockCode] TEXT NULL,
    [DataDate] TEXT NULL,
    [type] TEXT NULL,
    [date] TEXT NULL,
    [declarationDate] TEXT NULL,
    [dataList] TEXT NULL,
    [top5Customer] TEXT NULL,
    [PayloadJson] TEXT NOT NULL DEFAULT '{}',
    [SyncedAtUtc] TEXT NOT NULL
);

CREATE INDEX IF NOT EXISTS [IX_lixinger_cn_customers_StockCode] ON [lixinger_cn_customers] ([StockCode]);
CREATE INDEX IF NOT EXISTS [IX_lixinger_cn_customers_DataDate] ON [lixinger_cn_customers] ([DataDate]);
