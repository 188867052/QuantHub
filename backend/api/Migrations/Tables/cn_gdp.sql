CREATE TABLE IF NOT EXISTS [cn_gdp] (
    [RowKey] TEXT NOT NULL CONSTRAINT [PK_cn_gdp] PRIMARY KEY,
    [StockCode] TEXT NULL,
    [DataDate] TEXT NULL,
    [quarter] TEXT NULL,
    [gdp] REAL NULL,
    [gdp_yoy] REAL NULL,
    [pi] REAL NULL,
    [pi_yoy] REAL NULL,
    [si] REAL NULL,
    [si_yoy] REAL NULL,
    [ti] REAL NULL,
    [ti_yoy] REAL NULL,
    [PayloadJson] TEXT NOT NULL DEFAULT '{}',
    [SyncedAtUtc] TEXT NOT NULL
);

CREATE INDEX IF NOT EXISTS [IX_cn_gdp_StockCode] ON [cn_gdp] ([StockCode]);
CREATE INDEX IF NOT EXISTS [IX_cn_gdp_DataDate] ON [cn_gdp] ([DataDate]);
