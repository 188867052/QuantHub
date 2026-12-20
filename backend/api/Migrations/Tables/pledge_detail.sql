CREATE TABLE IF NOT EXISTS [pledge_detail] (
    [RowKey] TEXT NOT NULL CONSTRAINT [PK_pledge_detail] PRIMARY KEY,
    [StockCode] TEXT NULL,
    [DataDate] TEXT NULL,
    [ann_date] TEXT NULL,
    [holder_name] TEXT NULL,
    [pledge_amount] REAL NULL,
    [start_date] TEXT NULL,
    [end_date] TEXT NULL,
    [is_release] TEXT NULL,
    [release_date] TEXT NULL,
    [pledgor] TEXT NULL,
    [holding_amount] REAL NULL,
    [pledged_amount] REAL NULL,
    [p_total_ratio] REAL NULL,
    [h_total_ratio] REAL NULL,
    [is_buyback] TEXT NULL,
    [PayloadJson] TEXT NOT NULL DEFAULT '{}',
    [SyncedAtUtc] TEXT NOT NULL
);

CREATE INDEX IF NOT EXISTS [IX_pledge_detail_StockCode] ON [pledge_detail] ([StockCode]);
CREATE INDEX IF NOT EXISTS [IX_pledge_detail_DataDate] ON [pledge_detail] ([DataDate]);
