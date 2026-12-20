CREATE TABLE IF NOT EXISTS [top10_cb_holders] (
    [RowKey] TEXT NOT NULL CONSTRAINT [PK_top10_cb_holders] PRIMARY KEY,
    [StockCode] TEXT NULL,
    [DataDate] TEXT NULL,
    [end_date] TEXT NULL,
    [holder_rank] INTEGER NULL,
    [holder_name] TEXT NULL,
    [hold_amount] REAL NULL,
    [hold_ratio] REAL NULL,
    [PayloadJson] TEXT NOT NULL DEFAULT '{}',
    [SyncedAtUtc] TEXT NOT NULL
);

CREATE INDEX IF NOT EXISTS [IX_top10_cb_holders_StockCode] ON [top10_cb_holders] ([StockCode]);
CREATE INDEX IF NOT EXISTS [IX_top10_cb_holders_DataDate] ON [top10_cb_holders] ([DataDate]);
