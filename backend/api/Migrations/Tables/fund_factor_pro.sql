CREATE TABLE IF NOT EXISTS [fund_factor_pro] (
    [RowKey] TEXT NOT NULL CONSTRAINT [PK_fund_factor_pro] PRIMARY KEY,
    [StockCode] TEXT NULL,
    [DataDate] TEXT NULL,
    [start_date] TEXT NULL,
    [end_date] TEXT NULL,
    [PayloadJson] TEXT NOT NULL DEFAULT '{}',
    [SyncedAtUtc] TEXT NOT NULL
);

CREATE INDEX IF NOT EXISTS [IX_fund_factor_pro_StockCode] ON [fund_factor_pro] ([StockCode]);
CREATE INDEX IF NOT EXISTS [IX_fund_factor_pro_DataDate] ON [fund_factor_pro] ([DataDate]);
