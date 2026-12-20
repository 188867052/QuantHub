CREATE TABLE IF NOT EXISTS [us_tltr] (
    [RowKey] TEXT NOT NULL CONSTRAINT [PK_us_tltr] PRIMARY KEY,
    [StockCode] TEXT NULL,
    [DataDate] TEXT NULL,
    [ltc] REAL NULL,
    [cmt] REAL NULL,
    [e_factor] REAL NULL,
    [PayloadJson] TEXT NOT NULL DEFAULT '{}',
    [SyncedAtUtc] TEXT NOT NULL
);

CREATE INDEX IF NOT EXISTS [IX_us_tltr_StockCode] ON [us_tltr] ([StockCode]);
CREATE INDEX IF NOT EXISTS [IX_us_tltr_DataDate] ON [us_tltr] ([DataDate]);
