CREATE TABLE IF NOT EXISTS [lixinger_cn_suppliers] (
    [RowKey] TEXT NOT NULL CONSTRAINT [PK_lixinger_cn_suppliers] PRIMARY KEY,
    [StockCode] TEXT NULL,
    [DataDate] TEXT NULL,
    [date] TEXT NULL,
    [declarationDate] TEXT NULL,
    [dataList] TEXT NULL,
    [top5Supplier] TEXT NULL,
    [PayloadJson] TEXT NOT NULL DEFAULT '{}',
    [SyncedAtUtc] TEXT NOT NULL
);

CREATE INDEX IF NOT EXISTS [IX_lixinger_cn_suppliers_StockCode] ON [lixinger_cn_suppliers] ([StockCode]);
CREATE INDEX IF NOT EXISTS [IX_lixinger_cn_suppliers_DataDate] ON [lixinger_cn_suppliers] ([DataDate]);
