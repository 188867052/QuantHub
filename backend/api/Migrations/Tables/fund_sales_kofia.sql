CREATE TABLE IF NOT EXISTS [fund_sales_kofia] (
    [RowKey] TEXT NOT NULL CONSTRAINT [PK_fund_sales_kofia] PRIMARY KEY,
    [StockCode] TEXT NULL,
    [DataDate] TEXT NULL,
    [value_type] TEXT NULL,
    [investment_region] TEXT NULL,
    [cis_type] TEXT NULL,
    [public_private] TEXT NULL,
    [fund_type] TEXT NULL,
    [securities_data] REAL NULL,
    [securities_ratio] REAL NULL,
    [bank_data] REAL NULL,
    [bank_ratio] REAL NULL,
    [insurance_data] REAL NULL,
    [insurance_ratio] REAL NULL,
    [others_data] REAL NULL,
    [others_ratio] REAL NULL,
    [total] REAL NULL,
    [PayloadJson] TEXT NOT NULL DEFAULT '{}',
    [SyncedAtUtc] TEXT NOT NULL
);

CREATE INDEX IF NOT EXISTS [IX_fund_sales_kofia_StockCode] ON [fund_sales_kofia] ([StockCode]);
CREATE INDEX IF NOT EXISTS [IX_fund_sales_kofia_DataDate] ON [fund_sales_kofia] ([DataDate]);
