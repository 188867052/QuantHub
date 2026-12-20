CREATE TABLE IF NOT EXISTS [stk_holdertrade] (
    [RowKey] TEXT NOT NULL CONSTRAINT [PK_stk_holdertrade] PRIMARY KEY,
    [StockCode] TEXT NULL,
    [DataDate] TEXT NULL,
    [ann_date] TEXT NULL,
    [holder_name] TEXT NULL,
    [holder_type] TEXT NULL,
    [in_de] TEXT NULL,
    [change_vol] REAL NULL,
    [change_ratio] REAL NULL,
    [after_share] REAL NULL,
    [after_ratio] REAL NULL,
    [avg_price] REAL NULL,
    [total_share] REAL NULL,
    [begin_date] TEXT NULL,
    [close_date] TEXT NULL,
    [cur_stage] TEXT NULL,
    [PayloadJson] TEXT NOT NULL DEFAULT '{}',
    [SyncedAtUtc] TEXT NOT NULL
);

CREATE INDEX IF NOT EXISTS [IX_stk_holdertrade_StockCode] ON [stk_holdertrade] ([StockCode]);
CREATE INDEX IF NOT EXISTS [IX_stk_holdertrade_DataDate] ON [stk_holdertrade] ([DataDate]);
