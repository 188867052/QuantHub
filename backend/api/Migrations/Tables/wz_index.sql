CREATE TABLE IF NOT EXISTS [wz_index] (
    [RowKey] TEXT NOT NULL CONSTRAINT [PK_wz_index] PRIMARY KEY,
    [StockCode] TEXT NULL,
    [DataDate] TEXT NULL,
    [comp_rate] REAL NULL,
    [center_rate] REAL NULL,
    [micro_rate] REAL NULL,
    [cm_rate] REAL NULL,
    [sdb_rate] REAL NULL,
    [om_rate] REAL NULL,
    [aa_rate] REAL NULL,
    [m1_rate] REAL NULL,
    [m3_rate] REAL NULL,
    [m6_rate] REAL NULL,
    [m12_rate] REAL NULL,
    [long_rate] REAL NULL,
    [PayloadJson] TEXT NOT NULL DEFAULT '{}',
    [SyncedAtUtc] TEXT NOT NULL
);

CREATE INDEX IF NOT EXISTS [IX_wz_index_StockCode] ON [wz_index] ([StockCode]);
CREATE INDEX IF NOT EXISTS [IX_wz_index_DataDate] ON [wz_index] ([DataDate]);
