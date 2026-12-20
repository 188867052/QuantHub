CREATE TABLE IF NOT EXISTS [fund_aum_amc_kofia] (
    [RowKey] TEXT NOT NULL CONSTRAINT [PK_fund_aum_amc_kofia] PRIMARY KEY,
    [StockCode] TEXT NULL,
    [DataDate] TEXT NULL,
    [value_type] TEXT NULL,
    [investment_region] TEXT NULL,
    [cis_type] TEXT NULL,
    [public_private] TEXT NULL,
    [company_name] TEXT NULL,
    [securities_equity] REAL NULL,
    [securities_hybrid_equity] REAL NULL,
    [securities_hybrid_bond] REAL NULL,
    [securities_bond] REAL NULL,
    [securities_fund_of_funds] REAL NULL,
    [short_term_finance] REAL NULL,
    [derivatives] REAL NULL,
    [real_estate] REAL NULL,
    [special_asset] REAL NULL,
    [hybrid_asset] REAL NULL,
    [pef] REAL NULL,
    [other_discretionary] REAL NULL,
    [total] REAL NULL,
    [under_fiduciary_mgmt] REAL NULL,
    [change_prev_day] REAL NULL,
    [change_prev_year] REAL NULL,
    [PayloadJson] TEXT NOT NULL DEFAULT '{}',
    [SyncedAtUtc] TEXT NOT NULL
);

CREATE INDEX IF NOT EXISTS [IX_fund_aum_amc_kofia_StockCode] ON [fund_aum_amc_kofia] ([StockCode]);
CREATE INDEX IF NOT EXISTS [IX_fund_aum_amc_kofia_DataDate] ON [fund_aum_amc_kofia] ([DataDate]);
