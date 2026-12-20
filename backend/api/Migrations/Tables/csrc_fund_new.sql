CREATE TABLE IF NOT EXISTS [csrc_fund_new] (
    [RowKey] TEXT NOT NULL CONSTRAINT [PK_csrc_fund_new] PRIMARY KEY,
    [StockCode] TEXT NULL,
    [DataDate] TEXT NULL,
    [title] TEXT NULL,
    [company] TEXT NULL,
    [fund_name] TEXT NULL,
    [type] TEXT NULL,
    [report_date] TEXT NULL,
    [status] TEXT NULL,
    [status_date] TEXT NULL,
    [report_category] TEXT NULL,
    [has_license] TEXT NULL,
    [PayloadJson] TEXT NOT NULL DEFAULT '{}',
    [SyncedAtUtc] TEXT NOT NULL
);

CREATE INDEX IF NOT EXISTS [IX_csrc_fund_new_StockCode] ON [csrc_fund_new] ([StockCode]);
CREATE INDEX IF NOT EXISTS [IX_csrc_fund_new_DataDate] ON [csrc_fund_new] ([DataDate]);
