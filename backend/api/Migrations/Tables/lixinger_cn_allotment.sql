CREATE TABLE IF NOT EXISTS [lixinger_cn_allotment] (
    [RowKey] TEXT NOT NULL CONSTRAINT [PK_lixinger_cn_allotment] PRIMARY KEY,
    [StockCode] TEXT NULL,
    [DataDate] TEXT NULL,
    [date] TEXT NULL,
    [allotmentPrice] REAL NULL,
    [allotmentRatio] REAL NULL,
    [declarationDate] TEXT NULL,
    [PayloadJson] TEXT NOT NULL DEFAULT '{}',
    [SyncedAtUtc] TEXT NOT NULL
);

CREATE INDEX IF NOT EXISTS [IX_lixinger_cn_allotment_StockCode] ON [lixinger_cn_allotment] ([StockCode]);
CREATE INDEX IF NOT EXISTS [IX_lixinger_cn_allotment_DataDate] ON [lixinger_cn_allotment] ([DataDate]);
