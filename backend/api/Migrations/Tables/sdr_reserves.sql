CREATE TABLE IF NOT EXISTS [sdr_reserves] (
    [RowKey] TEXT NOT NULL CONSTRAINT [PK_sdr_reserves] PRIMARY KEY,
    [StockCode] TEXT NULL,
    [DataDate] TEXT NULL,
    [month] TEXT NULL,
    [ann_date] TEXT NULL,
    [sdr_usd] REAL NULL,
    [sdr_sdr] REAL NULL,
    [usd_sdr] REAL NULL,
    [PayloadJson] TEXT NOT NULL DEFAULT '{}',
    [SyncedAtUtc] TEXT NOT NULL
);

CREATE INDEX IF NOT EXISTS [IX_sdr_reserves_StockCode] ON [sdr_reserves] ([StockCode]);
CREATE INDEX IF NOT EXISTS [IX_sdr_reserves_DataDate] ON [sdr_reserves] ([DataDate]);
