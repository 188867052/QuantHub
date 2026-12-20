CREATE TABLE IF NOT EXISTS [kpl_list] (
    [RowKey] TEXT NOT NULL CONSTRAINT [PK_kpl_list] PRIMARY KEY,
    [StockCode] TEXT NULL,
    [DataDate] TEXT NULL,
    [name] TEXT NULL,
    [lu_time] TEXT NULL,
    [ld_time] TEXT NULL,
    [open_time] TEXT NULL,
    [last_time] TEXT NULL,
    [lu_desc] TEXT NULL,
    [tag] TEXT NULL,
    [theme] TEXT NULL,
    [net_change] REAL NULL,
    [bid_amount] REAL NULL,
    [status] TEXT NULL,
    [bid_change] REAL NULL,
    [bid_turnover] REAL NULL,
    [lu_bid_vol] REAL NULL,
    [pct_chg] REAL NULL,
    [bid_pct_chg] REAL NULL,
    [rt_pct_chg] REAL NULL,
    [limit_order] REAL NULL,
    [amount] REAL NULL,
    [turnover_rate] REAL NULL,
    [free_float] REAL NULL,
    [lu_limit_order] REAL NULL,
    [PayloadJson] TEXT NOT NULL DEFAULT '{}',
    [SyncedAtUtc] TEXT NOT NULL
);

CREATE INDEX IF NOT EXISTS [IX_kpl_list_StockCode] ON [kpl_list] ([StockCode]);
CREATE INDEX IF NOT EXISTS [IX_kpl_list_DataDate] ON [kpl_list] ([DataDate]);
