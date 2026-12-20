CREATE TABLE IF NOT EXISTS [sf_month] (
    [RowKey] TEXT NOT NULL CONSTRAINT [PK_sf_month] PRIMARY KEY,
    [StockCode] TEXT NULL,
    [DataDate] TEXT NULL,
    [month] TEXT NULL,
    [inc_month] REAL NULL,
    [inc_cumval] REAL NULL,
    [stk_endval] REAL NULL,
    [PayloadJson] TEXT NOT NULL DEFAULT '{}',
    [SyncedAtUtc] TEXT NOT NULL
);

CREATE INDEX IF NOT EXISTS [IX_sf_month_StockCode] ON [sf_month] ([StockCode]);
CREATE INDEX IF NOT EXISTS [IX_sf_month_DataDate] ON [sf_month] ([DataDate]);
