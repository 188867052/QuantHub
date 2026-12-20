CREATE TABLE IF NOT EXISTS [dc_hot] (
    [RowKey] TEXT NOT NULL CONSTRAINT [PK_dc_hot] PRIMARY KEY,
    [StockCode] TEXT NULL,
    [DataDate] TEXT NULL,
    [data_type] TEXT NULL,
    [ts_name] TEXT NULL,
    [rank] INTEGER NULL,
    [pct_change] REAL NULL,
    [current_price] REAL NULL,
    [rank_time] TEXT NULL,
    [PayloadJson] TEXT NOT NULL DEFAULT '{}',
    [SyncedAtUtc] TEXT NOT NULL
);

CREATE INDEX IF NOT EXISTS [IX_dc_hot_StockCode] ON [dc_hot] ([StockCode]);
CREATE INDEX IF NOT EXISTS [IX_dc_hot_DataDate] ON [dc_hot] ([DataDate]);
