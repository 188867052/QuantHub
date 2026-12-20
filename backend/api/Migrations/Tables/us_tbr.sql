CREATE TABLE IF NOT EXISTS [us_tbr] (
    [RowKey] TEXT NOT NULL CONSTRAINT [PK_us_tbr] PRIMARY KEY,
    [StockCode] TEXT NULL,
    [DataDate] TEXT NULL,
    [w4_bd] REAL NULL,
    [w4_ce] REAL NULL,
    [w8_bd] REAL NULL,
    [w8_ce] REAL NULL,
    [w13_bd] REAL NULL,
    [w13_ce] REAL NULL,
    [w17_bd] REAL NULL,
    [w17_ce] REAL NULL,
    [w26_bd] REAL NULL,
    [w26_ce] REAL NULL,
    [w52_bd] REAL NULL,
    [w52_ce] REAL NULL,
    [PayloadJson] TEXT NOT NULL DEFAULT '{}',
    [SyncedAtUtc] TEXT NOT NULL
);

CREATE INDEX IF NOT EXISTS [IX_us_tbr_StockCode] ON [us_tbr] ([StockCode]);
CREATE INDEX IF NOT EXISTS [IX_us_tbr_DataDate] ON [us_tbr] ([DataDate]);
