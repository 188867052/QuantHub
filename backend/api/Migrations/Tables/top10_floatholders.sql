CREATE TABLE IF NOT EXISTS [top10_floatholders] (
    [RowKey] TEXT NOT NULL CONSTRAINT [PK_top10_floatholders] PRIMARY KEY,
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

CREATE INDEX IF NOT EXISTS [IX_top10_floatholders_StockCode] ON [top10_floatholders] ([StockCode]);
CREATE INDEX IF NOT EXISTS [IX_top10_floatholders_DataDate] ON [top10_floatholders] ([DataDate]);
