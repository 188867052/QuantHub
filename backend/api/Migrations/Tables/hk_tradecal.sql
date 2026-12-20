CREATE TABLE IF NOT EXISTS [hk_tradecal] (
    [RowKey] TEXT NOT NULL CONSTRAINT [PK_hk_tradecal] PRIMARY KEY,
    [StockCode] TEXT NULL,
    [DataDate] TEXT NULL,
    [cal_date] TEXT NULL,
    [is_open] INTEGER NULL,
    [pretrade_date] TEXT NULL,
    [PayloadJson] TEXT NOT NULL DEFAULT '{}',
    [SyncedAtUtc] TEXT NOT NULL
);

CREATE INDEX IF NOT EXISTS [IX_hk_tradecal_StockCode] ON [hk_tradecal] ([StockCode]);
CREATE INDEX IF NOT EXISTS [IX_hk_tradecal_DataDate] ON [hk_tradecal] ([DataDate]);
