CREATE TABLE IF NOT EXISTS [fund_overseas_kofia] (
    [RowKey] TEXT NOT NULL CONSTRAINT [PK_fund_overseas_kofia] PRIMARY KEY,
    [StockCode] TEXT NULL,
    [DataDate] TEXT NULL,
    [cis_type] TEXT NULL,
    [public_private] TEXT NULL,
    [fund_type] TEXT NULL,
    [overseas_fund_count] REAL NULL,
    [overseas_aum] REAL NULL,
    [overseas_nav] REAL NULL,
    [mixed_fund_count] REAL NULL,
    [mixed_aum] REAL NULL,
    [mixed_nav] REAL NULL,
    [PayloadJson] TEXT NOT NULL DEFAULT '{}',
    [SyncedAtUtc] TEXT NOT NULL
);

CREATE INDEX IF NOT EXISTS [IX_fund_overseas_kofia_StockCode] ON [fund_overseas_kofia] ([StockCode]);
CREATE INDEX IF NOT EXISTS [IX_fund_overseas_kofia_DataDate] ON [fund_overseas_kofia] ([DataDate]);
