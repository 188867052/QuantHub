CREATE TABLE IF NOT EXISTS [opt_vol_org] (
    [RowKey] TEXT NOT NULL CONSTRAINT [PK_opt_vol_org] PRIMARY KEY,
    [StockCode] TEXT NULL,
    [DataDate] TEXT NULL,
    [underlying_name] TEXT NULL,
    [exchange] TEXT NULL,
    [call_put] TEXT NULL,
    [total_trade_vol] REAL NULL,
    [rank_no] TEXT NULL,
    [org_name] TEXT NULL,
    [trade_vol] REAL NULL,
    [vol_ratio] REAL NULL,
    [PayloadJson] TEXT NOT NULL DEFAULT '{}',
    [SyncedAtUtc] TEXT NOT NULL
);

CREATE INDEX IF NOT EXISTS [IX_opt_vol_org_StockCode] ON [opt_vol_org] ([StockCode]);
CREATE INDEX IF NOT EXISTS [IX_opt_vol_org_DataDate] ON [opt_vol_org] ([DataDate]);
