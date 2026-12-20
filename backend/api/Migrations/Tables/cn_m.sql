CREATE TABLE IF NOT EXISTS [cn_m] (
    [RowKey] TEXT NOT NULL CONSTRAINT [PK_cn_m] PRIMARY KEY,
    [StockCode] TEXT NULL,
    [DataDate] TEXT NULL,
    [month] TEXT NULL,
    [m0] REAL NULL,
    [m0_yoy] REAL NULL,
    [m0_mom] REAL NULL,
    [m1] REAL NULL,
    [m1_yoy] REAL NULL,
    [m1_mom] REAL NULL,
    [m2] REAL NULL,
    [m2_yoy] REAL NULL,
    [m2_mom] REAL NULL,
    [PayloadJson] TEXT NOT NULL DEFAULT '{}',
    [SyncedAtUtc] TEXT NOT NULL
);

CREATE INDEX IF NOT EXISTS [IX_cn_m_StockCode] ON [cn_m] ([StockCode]);
CREATE INDEX IF NOT EXISTS [IX_cn_m_DataDate] ON [cn_m] ([DataDate]);
