CREATE TABLE IF NOT EXISTS [cb_rating] (
    [RowKey] TEXT NOT NULL CONSTRAINT [PK_cb_rating] PRIMARY KEY,
    [StockCode] TEXT NULL,
    [DataDate] TEXT NULL,
    [ann_date] TEXT NULL,
    [rating_date] TEXT NULL,
    [rating_com_name] TEXT NULL,
    [rating_way] TEXT NULL,
    [rating_type] TEXT NULL,
    [rating] TEXT NULL,
    [rating_outlook] TEXT NULL,
    [PayloadJson] TEXT NOT NULL DEFAULT '{}',
    [SyncedAtUtc] TEXT NOT NULL
);

CREATE INDEX IF NOT EXISTS [IX_cb_rating_StockCode] ON [cb_rating] ([StockCode]);
CREATE INDEX IF NOT EXISTS [IX_cb_rating_DataDate] ON [cb_rating] ([DataDate]);
