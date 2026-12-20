CREATE TABLE IF NOT EXISTS [hm_detail] (
    [RowKey] TEXT NOT NULL CONSTRAINT [PK_hm_detail] PRIMARY KEY,
    [StockCode] TEXT NULL,
    [DataDate] TEXT NULL,
    [ts_name] TEXT NULL,
    [buy_amount] REAL NULL,
    [sell_amount] REAL NULL,
    [net_amount] REAL NULL,
    [hm_name] TEXT NULL,
    [hm_orgs] TEXT NULL,
    [tag] TEXT NULL,
    [PayloadJson] TEXT NOT NULL DEFAULT '{}',
    [SyncedAtUtc] TEXT NOT NULL
);

CREATE INDEX IF NOT EXISTS [IX_hm_detail_StockCode] ON [hm_detail] ([StockCode]);
CREATE INDEX IF NOT EXISTS [IX_hm_detail_DataDate] ON [hm_detail] ([DataDate]);
