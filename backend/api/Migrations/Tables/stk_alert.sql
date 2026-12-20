CREATE TABLE IF NOT EXISTS [stk_alert] (
    [RowKey] TEXT NOT NULL CONSTRAINT [PK_stk_alert] PRIMARY KEY,
    [StockCode] TEXT NULL,
    [DataDate] TEXT NULL,
    [name] TEXT NULL,
    [start_date] TEXT NULL,
    [end_date] TEXT NULL,
    [type] TEXT NULL,
    [PayloadJson] TEXT NOT NULL DEFAULT '{}',
    [SyncedAtUtc] TEXT NOT NULL
);

CREATE INDEX IF NOT EXISTS [IX_stk_alert_StockCode] ON [stk_alert] ([StockCode]);
CREATE INDEX IF NOT EXISTS [IX_stk_alert_DataDate] ON [stk_alert] ([DataDate]);
