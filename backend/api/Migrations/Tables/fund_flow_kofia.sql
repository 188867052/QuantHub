CREATE TABLE IF NOT EXISTS [fund_flow_kofia] (
    [RowKey] TEXT NOT NULL CONSTRAINT [PK_fund_flow_kofia] PRIMARY KEY,
    [StockCode] TEXT NULL,
    [DataDate] TEXT NULL,
    [cis_type] TEXT NULL,
    [public_private] TEXT NULL,
    [fund_category] TEXT NULL,
    [etf_included] TEXT NULL,
    [total_establishment] REAL NULL,
    [total_termination] REAL NULL,
    [total_change] REAL NULL,
    [domestic_establishment] REAL NULL,
    [domestic_termination] REAL NULL,
    [domestic_change] REAL NULL,
    [overseas_establishment] REAL NULL,
    [overseas_termination] REAL NULL,
    [overseas_change] REAL NULL,
    [PayloadJson] TEXT NOT NULL DEFAULT '{}',
    [SyncedAtUtc] TEXT NOT NULL
);

CREATE INDEX IF NOT EXISTS [IX_fund_flow_kofia_StockCode] ON [fund_flow_kofia] ([StockCode]);
CREATE INDEX IF NOT EXISTS [IX_fund_flow_kofia_DataDate] ON [fund_flow_kofia] ([DataDate]);
