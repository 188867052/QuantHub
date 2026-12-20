CREATE TABLE IF NOT EXISTS [fund_nav] (
    [RowKey] TEXT NOT NULL CONSTRAINT [PK_fund_nav] PRIMARY KEY,
    [StockCode] TEXT NULL,
    [DataDate] TEXT NULL,
    [ann_date] TEXT NULL,
    [nav_date] TEXT NULL,
    [unit_nav] REAL NULL,
    [accum_nav] REAL NULL,
    [accum_div] REAL NULL,
    [net_asset] REAL NULL,
    [total_netasset] REAL NULL,
    [adj_nav] REAL NULL,
    [PayloadJson] TEXT NOT NULL DEFAULT '{}',
    [SyncedAtUtc] TEXT NOT NULL
);

CREATE INDEX IF NOT EXISTS [IX_fund_nav_StockCode] ON [fund_nav] ([StockCode]);
CREATE INDEX IF NOT EXISTS [IX_fund_nav_DataDate] ON [fund_nav] ([DataDate]);
