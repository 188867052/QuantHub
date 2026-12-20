CREATE TABLE IF NOT EXISTS [us_tradecal] (
    [RowKey] TEXT NOT NULL CONSTRAINT [PK_us_tradecal] PRIMARY KEY,
    [StockCode] TEXT NULL,
    [DataDate] TEXT NULL,
    [cal_date] TEXT NULL,
    [is_open] INTEGER NULL,
    [pretrade_date] TEXT NULL,
    [PayloadJson] TEXT NOT NULL DEFAULT '{}',
    [SyncedAtUtc] TEXT NOT NULL
);

CREATE INDEX IF NOT EXISTS [IX_us_tradecal_StockCode] ON [us_tradecal] ([StockCode]);
CREATE INDEX IF NOT EXISTS [IX_us_tradecal_DataDate] ON [us_tradecal] ([DataDate]);
