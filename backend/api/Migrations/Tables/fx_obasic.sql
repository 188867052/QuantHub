CREATE TABLE IF NOT EXISTS [fx_obasic] (
    [RowKey] TEXT NOT NULL CONSTRAINT [PK_fx_obasic] PRIMARY KEY,
    [StockCode] TEXT NULL,
    [DataDate] TEXT NULL,
    [name] TEXT NULL,
    [classify] TEXT NULL,
    [exchange] TEXT NULL,
    [min_unit] REAL NULL,
    [max_unit] REAL NULL,
    [pip] REAL NULL,
    [pip_cost] REAL NULL,
    [traget_spread] REAL NULL,
    [min_stop_distance] REAL NULL,
    [trading_hours] TEXT NULL,
    [break_time] TEXT NULL,
    [PayloadJson] TEXT NOT NULL DEFAULT '{}',
    [SyncedAtUtc] TEXT NOT NULL
);

CREATE INDEX IF NOT EXISTS [IX_fx_obasic_StockCode] ON [fx_obasic] ([StockCode]);
CREATE INDEX IF NOT EXISTS [IX_fx_obasic_DataDate] ON [fx_obasic] ([DataDate]);
