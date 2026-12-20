CREATE TABLE IF NOT EXISTS [limit_list_d] (
    [RowKey] TEXT NOT NULL CONSTRAINT [PK_limit_list_d] PRIMARY KEY,
    [StockCode] TEXT NULL,
    [DataDate] TEXT NULL,
    [industry] TEXT NULL,
    [name] TEXT NULL,
    [close] REAL NULL,
    [pct_chg] REAL NULL,
    [amount] REAL NULL,
    [limit_amount] REAL NULL,
    [float_mv] REAL NULL,
    [total_mv] REAL NULL,
    [turnover_ratio] REAL NULL,
    [fd_amount] REAL NULL,
    [first_time] TEXT NULL,
    [last_time] TEXT NULL,
    [open_times] INTEGER NULL,
    [up_stat] TEXT NULL,
    [limit_times] INTEGER NULL,
    [limit] TEXT NULL,
    [PayloadJson] TEXT NOT NULL DEFAULT '{}',
    [SyncedAtUtc] TEXT NOT NULL
);

CREATE INDEX IF NOT EXISTS [IX_limit_list_d_StockCode] ON [limit_list_d] ([StockCode]);
CREATE INDEX IF NOT EXISTS [IX_limit_list_d_DataDate] ON [limit_list_d] ([DataDate]);
