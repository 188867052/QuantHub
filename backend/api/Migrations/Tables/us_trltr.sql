CREATE TABLE IF NOT EXISTS [us_trltr] (
    [RowKey] TEXT NOT NULL CONSTRAINT [PK_us_trltr] PRIMARY KEY,
    [StockCode] TEXT NULL,
    [DataDate] TEXT NULL,
    [ltr_avg] REAL NULL,
    [PayloadJson] TEXT NOT NULL DEFAULT '{}',
    [SyncedAtUtc] TEXT NOT NULL
);

CREATE INDEX IF NOT EXISTS [IX_us_trltr_StockCode] ON [us_trltr] ([StockCode]);
CREATE INDEX IF NOT EXISTS [IX_us_trltr_DataDate] ON [us_trltr] ([DataDate]);
