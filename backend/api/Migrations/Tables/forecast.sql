CREATE TABLE IF NOT EXISTS [forecast] (
    [RowKey] TEXT NOT NULL CONSTRAINT [PK_forecast] PRIMARY KEY,
    [StockCode] TEXT NULL,
    [DataDate] TEXT NULL,
    [ann_date] TEXT NULL,
    [end_date] TEXT NULL,
    [type] TEXT NULL,
    [p_change_min] REAL NULL,
    [p_change_max] REAL NULL,
    [net_profit_min] REAL NULL,
    [net_profit_max] REAL NULL,
    [last_parent_net] REAL NULL,
    [first_ann_date] TEXT NULL,
    [summary] TEXT NULL,
    [change_reason] TEXT NULL,
    [PayloadJson] TEXT NOT NULL DEFAULT '{}',
    [SyncedAtUtc] TEXT NOT NULL
);

CREATE INDEX IF NOT EXISTS [IX_forecast_StockCode] ON [forecast] ([StockCode]);
CREATE INDEX IF NOT EXISTS [IX_forecast_DataDate] ON [forecast] ([DataDate]);
