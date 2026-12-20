CREATE TABLE IF NOT EXISTS [fund_adj] (
    [RowKey] TEXT NOT NULL CONSTRAINT [PK_fund_adj] PRIMARY KEY,
    [StockCode] TEXT NULL,
    [DataDate] TEXT NULL,
    [adj_factor] REAL NULL,
    [PayloadJson] TEXT NOT NULL DEFAULT '{}',
    [SyncedAtUtc] TEXT NOT NULL
);

CREATE INDEX IF NOT EXISTS [IX_fund_adj_StockCode] ON [fund_adj] ([StockCode]);
CREATE INDEX IF NOT EXISTS [IX_fund_adj_DataDate] ON [fund_adj] ([DataDate]);
