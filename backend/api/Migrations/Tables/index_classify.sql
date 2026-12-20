CREATE TABLE IF NOT EXISTS [index_classify] (
    [RowKey] TEXT NOT NULL CONSTRAINT [PK_index_classify] PRIMARY KEY,
    [StockCode] TEXT NULL,
    [DataDate] TEXT NULL,
    [index_code] TEXT NULL,
    [industry_name] TEXT NULL,
    [parent_code] TEXT NULL,
    [level] TEXT NULL,
    [industry_code] TEXT NULL,
    [is_pub] TEXT NULL,
    [src] TEXT NULL,
    [PayloadJson] TEXT NOT NULL DEFAULT '{}',
    [SyncedAtUtc] TEXT NOT NULL
);

CREATE INDEX IF NOT EXISTS [IX_index_classify_StockCode] ON [index_classify] ([StockCode]);
CREATE INDEX IF NOT EXISTS [IX_index_classify_DataDate] ON [index_classify] ([DataDate]);
