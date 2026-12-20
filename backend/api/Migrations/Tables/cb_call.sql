CREATE TABLE IF NOT EXISTS [cb_call] (
    [RowKey] TEXT NOT NULL CONSTRAINT [PK_cb_call] PRIMARY KEY,
    [StockCode] TEXT NULL,
    [DataDate] TEXT NULL,
    [call_type] TEXT NULL,
    [is_call] TEXT NULL,
    [ann_date] TEXT NULL,
    [call_date] TEXT NULL,
    [call_price] REAL NULL,
    [call_price_tax] REAL NULL,
    [call_vol] REAL NULL,
    [call_amount] REAL NULL,
    [payment_date] TEXT NULL,
    [call_reg_date] TEXT NULL,
    [PayloadJson] TEXT NOT NULL DEFAULT '{}',
    [SyncedAtUtc] TEXT NOT NULL
);

CREATE INDEX IF NOT EXISTS [IX_cb_call_StockCode] ON [cb_call] ([StockCode]);
CREATE INDEX IF NOT EXISTS [IX_cb_call_DataDate] ON [cb_call] ([DataDate]);
