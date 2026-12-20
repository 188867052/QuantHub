CREATE TABLE IF NOT EXISTS [gold_reserves] (
    [RowKey] TEXT NOT NULL CONSTRAINT [PK_gold_reserves] PRIMARY KEY,
    [StockCode] TEXT NULL,
    [DataDate] TEXT NULL,
    [month] TEXT NULL,
    [ann_date] TEXT NULL,
    [gold_usd] REAL NULL,
    [gold_sdr] REAL NULL,
    [usd_sdr] REAL NULL,
    [gold_oz] REAL NULL,
    [PayloadJson] TEXT NOT NULL DEFAULT '{}',
    [SyncedAtUtc] TEXT NOT NULL
);

CREATE INDEX IF NOT EXISTS [IX_gold_reserves_StockCode] ON [gold_reserves] ([StockCode]);
CREATE INDEX IF NOT EXISTS [IX_gold_reserves_DataDate] ON [gold_reserves] ([DataDate]);
