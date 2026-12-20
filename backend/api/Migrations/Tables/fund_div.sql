CREATE TABLE IF NOT EXISTS [fund_div] (
    [RowKey] TEXT NOT NULL CONSTRAINT [PK_fund_div] PRIMARY KEY,
    [StockCode] TEXT NULL,
    [DataDate] TEXT NULL,
    [ann_date] TEXT NULL,
    [imp_anndate] TEXT NULL,
    [base_date] TEXT NULL,
    [div_proc] TEXT NULL,
    [record_date] TEXT NULL,
    [ex_date] TEXT NULL,
    [pay_date] TEXT NULL,
    [earpay_date] TEXT NULL,
    [net_ex_date] TEXT NULL,
    [div_cash] REAL NULL,
    [base_unit] REAL NULL,
    [ear_distr] REAL NULL,
    [ear_amount] REAL NULL,
    [account_date] TEXT NULL,
    [base_year] TEXT NULL,
    [PayloadJson] TEXT NOT NULL DEFAULT '{}',
    [SyncedAtUtc] TEXT NOT NULL
);

CREATE INDEX IF NOT EXISTS [IX_fund_div_StockCode] ON [fund_div] ([StockCode]);
CREATE INDEX IF NOT EXISTS [IX_fund_div_DataDate] ON [fund_div] ([DataDate]);
