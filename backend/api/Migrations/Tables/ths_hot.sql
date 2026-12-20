CREATE TABLE IF NOT EXISTS [ths_hot] (
    [RowKey] TEXT NOT NULL CONSTRAINT [PK_ths_hot] PRIMARY KEY,
    [StockCode] TEXT NULL,
    [DataDate] TEXT NULL,
    [data_type] TEXT NULL,
    [ts_name] TEXT NULL,
    [rank] INTEGER NULL,
    [pct_change] REAL NULL,
    [current_price] REAL NULL,
    [concept] TEXT NULL,
    [rank_reason] TEXT NULL,
    [hot] REAL NULL,
    [rank_time] TEXT NULL,
    [PayloadJson] TEXT NOT NULL DEFAULT '{}',
    [SyncedAtUtc] TEXT NOT NULL
);

CREATE INDEX IF NOT EXISTS [IX_ths_hot_StockCode] ON [ths_hot] ([StockCode]);
CREATE INDEX IF NOT EXISTS [IX_ths_hot_DataDate] ON [ths_hot] ([DataDate]);
