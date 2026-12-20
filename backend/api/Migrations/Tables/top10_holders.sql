CREATE TABLE IF NOT EXISTS [top10_holders] (
    [RowKey] TEXT NOT NULL CONSTRAINT [PK_top10_holders] PRIMARY KEY,
    [StockCode] TEXT NULL,
    [DataDate] TEXT NULL,
    [ann_date] TEXT NULL,
    [end_date] TEXT NULL,
    [holder_name] TEXT NULL,
    [hold_amount] REAL NULL,
    [hold_ratio] REAL NULL,
    [hold_float_ratio] REAL NULL,
    [hold_change] REAL NULL,
    [holder_type] TEXT NULL,
    [PayloadJson] TEXT NOT NULL DEFAULT '{}',
    [SyncedAtUtc] TEXT NOT NULL
);

CREATE INDEX IF NOT EXISTS [IX_top10_holders_StockCode] ON [top10_holders] ([StockCode]);
CREATE INDEX IF NOT EXISTS [IX_top10_holders_DataDate] ON [top10_holders] ([DataDate]);
