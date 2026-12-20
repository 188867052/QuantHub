CREATE TABLE IF NOT EXISTS [us_tycr] (
    [RowKey] TEXT NOT NULL CONSTRAINT [PK_us_tycr] PRIMARY KEY,
    [StockCode] TEXT NULL,
    [DataDate] TEXT NULL,
    [m1] REAL NULL,
    [m2] REAL NULL,
    [m3] REAL NULL,
    [m4] REAL NULL,
    [m6] REAL NULL,
    [y1] REAL NULL,
    [y2] REAL NULL,
    [y3] REAL NULL,
    [y5] REAL NULL,
    [y7] REAL NULL,
    [y10] REAL NULL,
    [y20] REAL NULL,
    [y30] REAL NULL,
    [PayloadJson] TEXT NOT NULL DEFAULT '{}',
    [SyncedAtUtc] TEXT NOT NULL
);

CREATE INDEX IF NOT EXISTS [IX_us_tycr_StockCode] ON [us_tycr] ([StockCode]);
CREATE INDEX IF NOT EXISTS [IX_us_tycr_DataDate] ON [us_tycr] ([DataDate]);
