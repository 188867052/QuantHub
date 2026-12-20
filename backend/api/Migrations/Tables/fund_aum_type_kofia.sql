CREATE TABLE IF NOT EXISTS [fund_aum_type_kofia] (
    [RowKey] TEXT NOT NULL CONSTRAINT [PK_fund_aum_type_kofia] PRIMARY KEY,
    [StockCode] TEXT NULL,
    [DataDate] TEXT NULL,
    [equity] REAL NULL,
    [hybrid_equity] REAL NULL,
    [hybrid_bond] REAL NULL,
    [bond] REAL NULL,
    [fund_of_funds] REAL NULL,
    [short_term_finance] REAL NULL,
    [derivatives] REAL NULL,
    [real_estate] REAL NULL,
    [special_asset] REAL NULL,
    [hybrid_asset] REAL NULL,
    [total] REAL NULL,
    [PayloadJson] TEXT NOT NULL DEFAULT '{}',
    [SyncedAtUtc] TEXT NOT NULL
);

CREATE INDEX IF NOT EXISTS [IX_fund_aum_type_kofia_StockCode] ON [fund_aum_type_kofia] ([StockCode]);
CREATE INDEX IF NOT EXISTS [IX_fund_aum_type_kofia_DataDate] ON [fund_aum_type_kofia] ([DataDate]);
