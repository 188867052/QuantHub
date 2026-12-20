CREATE TABLE IF NOT EXISTS [eco_cal] (
    [RowKey] TEXT NOT NULL CONSTRAINT [PK_eco_cal] PRIMARY KEY,
    [StockCode] TEXT NULL,
    [DataDate] TEXT NULL,
    [time] TEXT NULL,
    [currency] TEXT NULL,
    [country] TEXT NULL,
    [event] TEXT NULL,
    [value] TEXT NULL,
    [pre_value] TEXT NULL,
    [fore_value] TEXT NULL,
    [PayloadJson] TEXT NOT NULL DEFAULT '{}',
    [SyncedAtUtc] TEXT NOT NULL
);

CREATE INDEX IF NOT EXISTS [IX_eco_cal_StockCode] ON [eco_cal] ([StockCode]);
CREATE INDEX IF NOT EXISTS [IX_eco_cal_DataDate] ON [eco_cal] ([DataDate]);
