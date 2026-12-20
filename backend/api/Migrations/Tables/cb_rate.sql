CREATE TABLE IF NOT EXISTS [cb_rate] (
    [RowKey] TEXT NOT NULL CONSTRAINT [PK_cb_rate] PRIMARY KEY,
    [StockCode] TEXT NULL,
    [DataDate] TEXT NULL,
    [rate_freq] INTEGER NULL,
    [rate_start_date] TEXT NULL,
    [rate_end_date] TEXT NULL,
    [coupon_rate] REAL NULL,
    [PayloadJson] TEXT NOT NULL DEFAULT '{}',
    [SyncedAtUtc] TEXT NOT NULL
);

CREATE INDEX IF NOT EXISTS [IX_cb_rate_StockCode] ON [cb_rate] ([StockCode]);
CREATE INDEX IF NOT EXISTS [IX_cb_rate_DataDate] ON [cb_rate] ([DataDate]);
