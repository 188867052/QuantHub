CREATE TABLE IF NOT EXISTS [cn_schedule] (
    [RowKey] TEXT NOT NULL CONSTRAINT [PK_cn_schedule] PRIMARY KEY,
    [StockCode] TEXT NULL,
    [DataDate] TEXT NULL,
    [month] TEXT NULL,
    [publish_date] TEXT NULL,
    [title] TEXT NULL,
    [issuing_org] TEXT NULL,
    [data_api] TEXT NULL,
    [PayloadJson] TEXT NOT NULL DEFAULT '{}',
    [SyncedAtUtc] TEXT NOT NULL
);

CREATE INDEX IF NOT EXISTS [IX_cn_schedule_StockCode] ON [cn_schedule] ([StockCode]);
CREATE INDEX IF NOT EXISTS [IX_cn_schedule_DataDate] ON [cn_schedule] ([DataDate]);
