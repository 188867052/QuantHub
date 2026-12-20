CREATE TABLE IF NOT EXISTS [slb_sec] (
    [RowKey] TEXT NOT NULL CONSTRAINT [PK_slb_sec] PRIMARY KEY,
    [StockCode] TEXT NULL,
    [DataDate] TEXT NULL,
    [name] TEXT NULL,
    [ope_inv] REAL NULL,
    [lent_qnt] REAL NULL,
    [cls_inv] REAL NULL,
    [end_bal] REAL NULL,
    [PayloadJson] TEXT NOT NULL DEFAULT '{}',
    [SyncedAtUtc] TEXT NOT NULL
);

CREATE INDEX IF NOT EXISTS [IX_slb_sec_StockCode] ON [slb_sec] ([StockCode]);
CREATE INDEX IF NOT EXISTS [IX_slb_sec_DataDate] ON [slb_sec] ([DataDate]);
