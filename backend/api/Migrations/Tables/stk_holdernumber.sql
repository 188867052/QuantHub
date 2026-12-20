CREATE TABLE IF NOT EXISTS [stk_holdernumber] (
    [RowKey] TEXT NOT NULL CONSTRAINT [PK_stk_holdernumber] PRIMARY KEY,
    [StockCode] TEXT NULL,
    [DataDate] TEXT NULL,
    [ann_date] TEXT NULL,
    [end_date] TEXT NULL,
    [holder_num] INTEGER NULL,
    [PayloadJson] TEXT NOT NULL DEFAULT '{}',
    [SyncedAtUtc] TEXT NOT NULL
);

CREATE INDEX IF NOT EXISTS [IX_stk_holdernumber_StockCode] ON [stk_holdernumber] ([StockCode]);
CREATE INDEX IF NOT EXISTS [IX_stk_holdernumber_DataDate] ON [stk_holdernumber] ([DataDate]);
