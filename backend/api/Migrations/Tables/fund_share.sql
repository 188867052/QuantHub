CREATE TABLE IF NOT EXISTS [fund_share] (
    [RowKey] TEXT NOT NULL CONSTRAINT [PK_fund_share] PRIMARY KEY,
    [StockCode] TEXT NULL,
    [DataDate] TEXT NULL,
    [fd_share] REAL NULL,
    [PayloadJson] TEXT NOT NULL DEFAULT '{}',
    [SyncedAtUtc] TEXT NOT NULL
);

CREATE INDEX IF NOT EXISTS [IX_fund_share_StockCode] ON [fund_share] ([StockCode]);
CREATE INDEX IF NOT EXISTS [IX_fund_share_DataDate] ON [fund_share] ([DataDate]);
