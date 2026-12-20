CREATE TABLE IF NOT EXISTS [us_job_offers] (
    [RowKey] TEXT NOT NULL CONSTRAINT [PK_us_job_offers] PRIMARY KEY,
    [StockCode] TEXT NULL,
    [DataDate] TEXT NULL,
    [ts_date] TEXT NULL,
    [category] TEXT NULL,
    [unit] TEXT NULL,
    [value] REAL NULL,
    [PayloadJson] TEXT NOT NULL DEFAULT '{}',
    [SyncedAtUtc] TEXT NOT NULL
);

CREATE INDEX IF NOT EXISTS [IX_us_job_offers_StockCode] ON [us_job_offers] ([StockCode]);
CREATE INDEX IF NOT EXISTS [IX_us_job_offers_DataDate] ON [us_job_offers] ([DataDate]);
