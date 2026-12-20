CREATE TABLE IF NOT EXISTS [slb_len_mm] (
    [RowKey] TEXT NOT NULL CONSTRAINT [PK_slb_len_mm] PRIMARY KEY,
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

CREATE INDEX IF NOT EXISTS [IX_slb_len_mm_StockCode] ON [slb_len_mm] ([StockCode]);
CREATE INDEX IF NOT EXISTS [IX_slb_len_mm_DataDate] ON [slb_len_mm] ([DataDate]);
