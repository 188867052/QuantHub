CREATE TABLE IF NOT EXISTS [dividend] (
    [RowKey] TEXT NOT NULL CONSTRAINT [PK_dividend] PRIMARY KEY,
    [StockCode] TEXT NULL,
    [DataDate] TEXT NULL,
    [end_date] TEXT NULL,
    [ann_date] TEXT NULL,
    [div_proc] TEXT NULL,
    [stk_div] REAL NULL,
    [stk_bo_rate] REAL NULL,
    [stk_co_rate] REAL NULL,
    [cash_div] REAL NULL,
    [cash_div_tax] REAL NULL,
    [record_date] TEXT NULL,
    [ex_date] TEXT NULL,
    [pay_date] TEXT NULL,
    [div_listdate] TEXT NULL,
    [imp_ann_date] TEXT NULL,
    [base_date] TEXT NULL,
    [base_share] REAL NULL,
    [PayloadJson] TEXT NOT NULL DEFAULT '{}',
    [SyncedAtUtc] TEXT NOT NULL
);

CREATE INDEX IF NOT EXISTS [IX_dividend_StockCode] ON [dividend] ([StockCode]);
CREATE INDEX IF NOT EXISTS [IX_dividend_DataDate] ON [dividend] ([DataDate]);
