CREATE TABLE IF NOT EXISTS [margin_mkt_m] (
    [RowKey] TEXT NOT NULL CONSTRAINT [PK_margin_mkt_m] PRIMARY KEY,
    [StockCode] TEXT NULL,
    [DataDate] TEXT NULL,
    [month] TEXT NULL,
    [tgt_sec_cnt] TEXT NULL,
    [rzmre] REAL NULL,
    [rq_mre_amt] REAL NULL,
    [rzrq_mre_amt] REAL NULL,
    [rzye] REAL NULL,
    [rqye] REAL NULL,
    [rzrqye] REAL NULL,
    [broker_cnt] TEXT NULL,
    [dept_cnt] TEXT NULL,
    [end_acct_cnt] REAL NULL,
    [new_acct_cnt] REAL NULL,
    [margin_stk_val] REAL NULL,
    [margin_bond_fund] REAL NULL,
    [margin_sec_val] REAL NULL,
    [margin_cash] REAL NULL,
    [margin_other_val] REAL NULL,
    [margin_total_val] REAL NULL,
    [avg_maint_ratio] REAL NULL,
    [PayloadJson] TEXT NOT NULL DEFAULT '{}',
    [SyncedAtUtc] TEXT NOT NULL
);

CREATE INDEX IF NOT EXISTS [IX_margin_mkt_m_StockCode] ON [margin_mkt_m] ([StockCode]);
CREATE INDEX IF NOT EXISTS [IX_margin_mkt_m_DataDate] ON [margin_mkt_m] ([DataDate]);
