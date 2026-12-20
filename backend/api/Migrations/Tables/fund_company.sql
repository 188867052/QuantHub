CREATE TABLE IF NOT EXISTS [fund_company] (
    [RowKey] TEXT NOT NULL CONSTRAINT [PK_fund_company] PRIMARY KEY,
    [StockCode] TEXT NULL,
    [DataDate] TEXT NULL,
    [name] TEXT NULL,
    [shortname] TEXT NULL,
    [short_enname] TEXT NULL,
    [province] TEXT NULL,
    [city] TEXT NULL,
    [address] TEXT NULL,
    [phone] TEXT NULL,
    [office] TEXT NULL,
    [website] TEXT NULL,
    [chairman] TEXT NULL,
    [manager] TEXT NULL,
    [reg_capital] REAL NULL,
    [setup_date] TEXT NULL,
    [end_date] TEXT NULL,
    [employees] REAL NULL,
    [main_business] TEXT NULL,
    [org_code] TEXT NULL,
    [credit_code] TEXT NULL,
    [PayloadJson] TEXT NOT NULL DEFAULT '{}',
    [SyncedAtUtc] TEXT NOT NULL
);

CREATE INDEX IF NOT EXISTS [IX_fund_company_StockCode] ON [fund_company] ([StockCode]);
CREATE INDEX IF NOT EXISTS [IX_fund_company_DataDate] ON [fund_company] ([DataDate]);
