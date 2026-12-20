CREATE TABLE IF NOT EXISTS [fund_basic] (
    [RowKey] TEXT NOT NULL CONSTRAINT [PK_fund_basic] PRIMARY KEY,
    [StockCode] TEXT NULL,
    [DataDate] TEXT NULL,
    [name] TEXT NULL,
    [management] TEXT NULL,
    [custodian] TEXT NULL,
    [fund_type] TEXT NULL,
    [found_date] TEXT NULL,
    [due_date] TEXT NULL,
    [list_date] TEXT NULL,
    [issue_date] TEXT NULL,
    [delist_date] TEXT NULL,
    [issue_amount] REAL NULL,
    [m_fee] REAL NULL,
    [c_fee] REAL NULL,
    [duration_year] REAL NULL,
    [p_value] REAL NULL,
    [min_amount] REAL NULL,
    [exp_return] REAL NULL,
    [benchmark] TEXT NULL,
    [status] TEXT NULL,
    [invest_type] TEXT NULL,
    [type] TEXT NULL,
    [trustee] TEXT NULL,
    [purc_startdate] TEXT NULL,
    [redm_startdate] TEXT NULL,
    [market] TEXT NULL,
    [PayloadJson] TEXT NOT NULL DEFAULT '{}',
    [SyncedAtUtc] TEXT NOT NULL
);

CREATE INDEX IF NOT EXISTS [IX_fund_basic_StockCode] ON [fund_basic] ([StockCode]);
CREATE INDEX IF NOT EXISTS [IX_fund_basic_DataDate] ON [fund_basic] ([DataDate]);
