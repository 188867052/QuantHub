CREATE TABLE IF NOT EXISTS [cb_factor_pro] (
    [RowKey] TEXT NOT NULL CONSTRAINT [PK_cb_factor_pro] PRIMARY KEY,
    [StockCode] TEXT NULL,
    [DataDate] TEXT NULL,
    [start_date] TEXT NULL,
    [end_date] TEXT NULL,
    [PayloadJson] TEXT NOT NULL DEFAULT '{}',
    [SyncedAtUtc] TEXT NOT NULL
);

CREATE INDEX IF NOT EXISTS [IX_cb_factor_pro_StockCode] ON [cb_factor_pro] ([StockCode]);
CREATE INDEX IF NOT EXISTS [IX_cb_factor_pro_DataDate] ON [cb_factor_pro] ([DataDate]);
