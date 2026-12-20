CREATE TABLE IF NOT EXISTS [limit_list_ths] (
    [RowKey] TEXT NOT NULL CONSTRAINT [PK_limit_list_ths] PRIMARY KEY,
    [StockCode] TEXT NULL,
    [DataDate] TEXT NULL,
    [name] TEXT NULL,
    [price] REAL NULL,
    [pct_chg] REAL NULL,
    [open_num] INTEGER NULL,
    [lu_desc] TEXT NULL,
    [limit_type] TEXT NULL,
    [tag] TEXT NULL,
    [status] TEXT NULL,
    [first_lu_time] TEXT NULL,
    [last_lu_time] TEXT NULL,
    [first_ld_time] TEXT NULL,
    [last_ld_time] TEXT NULL,
    [limit_order] REAL NULL,
    [limit_amount] REAL NULL,
    [turnover_rate] REAL NULL,
    [free_float] REAL NULL,
    [lu_limit_order] REAL NULL,
    [limit_up_suc_rate] REAL NULL,
    [turnover] REAL NULL,
    [rise_rate] REAL NULL,
    [sum_float] REAL NULL,
    [market_type] TEXT NULL,
    [PayloadJson] TEXT NOT NULL DEFAULT '{}',
    [SyncedAtUtc] TEXT NOT NULL
);

CREATE INDEX IF NOT EXISTS [IX_limit_list_ths_StockCode] ON [limit_list_ths] ([StockCode]);
CREATE INDEX IF NOT EXISTS [IX_limit_list_ths_DataDate] ON [limit_list_ths] ([DataDate]);
