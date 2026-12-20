CREATE TABLE IF NOT EXISTS [margin_coll] (
    [RowKey] TEXT NOT NULL CONSTRAINT [PK_margin_coll] PRIMARY KEY,
    [StockCode] TEXT NULL,
    [DataDate] TEXT NULL,
    [seq_no] INTEGER NULL,
    [name] TEXT NULL,
    [pre_qty] REAL NULL,
    [change_qty] REAL NULL,
    [qty] REAL NULL,
    [guar_mcap] REAL NULL,
    [total_mcap] REAL NULL,
    [guar_ratio] REAL NULL,
    [PayloadJson] TEXT NOT NULL DEFAULT '{}',
    [SyncedAtUtc] TEXT NOT NULL
);

CREATE INDEX IF NOT EXISTS [IX_margin_coll_StockCode] ON [margin_coll] ([StockCode]);
CREATE INDEX IF NOT EXISTS [IX_margin_coll_DataDate] ON [margin_coll] ([DataDate]);
