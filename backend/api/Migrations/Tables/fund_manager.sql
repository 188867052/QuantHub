CREATE TABLE IF NOT EXISTS [fund_manager] (
    [RowKey] TEXT NOT NULL CONSTRAINT [PK_fund_manager] PRIMARY KEY,
    [StockCode] TEXT NULL,
    [DataDate] TEXT NULL,
    [ann_date] TEXT NULL,
    [name] TEXT NULL,
    [gender] TEXT NULL,
    [birth_year] TEXT NULL,
    [edu] TEXT NULL,
    [nationality] TEXT NULL,
    [begin_date] TEXT NULL,
    [end_date] TEXT NULL,
    [resume] TEXT NULL,
    [PayloadJson] TEXT NOT NULL DEFAULT '{}',
    [SyncedAtUtc] TEXT NOT NULL
);

CREATE INDEX IF NOT EXISTS [IX_fund_manager_StockCode] ON [fund_manager] ([StockCode]);
CREATE INDEX IF NOT EXISTS [IX_fund_manager_DataDate] ON [fund_manager] ([DataDate]);
