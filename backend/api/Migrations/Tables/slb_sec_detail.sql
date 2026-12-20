CREATE TABLE IF NOT EXISTS [slb_sec_detail] (
    [RowKey] TEXT NOT NULL CONSTRAINT [PK_slb_sec_detail] PRIMARY KEY,
    [StockCode] TEXT NULL,
    [DataDate] TEXT NULL,
    [name] TEXT NULL,
    [tenor] TEXT NULL,
    [fee_rate] REAL NULL,
    [lent_qnt] REAL NULL,
    [PayloadJson] TEXT NOT NULL DEFAULT '{}',
    [SyncedAtUtc] TEXT NOT NULL
);

CREATE INDEX IF NOT EXISTS [IX_slb_sec_detail_StockCode] ON [slb_sec_detail] ([StockCode]);
CREATE INDEX IF NOT EXISTS [IX_slb_sec_detail_DataDate] ON [slb_sec_detail] ([DataDate]);
