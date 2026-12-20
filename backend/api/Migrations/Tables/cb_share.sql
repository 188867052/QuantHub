CREATE TABLE IF NOT EXISTS [cb_share] (
    [RowKey] TEXT NOT NULL CONSTRAINT [PK_cb_share] PRIMARY KEY,
    [StockCode] TEXT NULL,
    [DataDate] TEXT NULL,
    [bond_short_name] TEXT NULL,
    [publish_date] TEXT NULL,
    [end_date] TEXT NULL,
    [issue_size] REAL NULL,
    [convert_price_initial] REAL NULL,
    [convert_price] REAL NULL,
    [convert_val] REAL NULL,
    [convert_vol] REAL NULL,
    [convert_ratio] REAL NULL,
    [acc_convert_val] REAL NULL,
    [acc_convert_vol] REAL NULL,
    [acc_convert_ratio] REAL NULL,
    [remain_size] REAL NULL,
    [total_shares] REAL NULL,
    [PayloadJson] TEXT NOT NULL DEFAULT '{}',
    [SyncedAtUtc] TEXT NOT NULL
);

CREATE INDEX IF NOT EXISTS [IX_cb_share_StockCode] ON [cb_share] ([StockCode]);
CREATE INDEX IF NOT EXISTS [IX_cb_share_DataDate] ON [cb_share] ([DataDate]);
