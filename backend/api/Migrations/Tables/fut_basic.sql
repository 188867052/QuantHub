CREATE TABLE IF NOT EXISTS [fut_basic] (
    [RowKey] TEXT NOT NULL CONSTRAINT [PK_fut_basic] PRIMARY KEY,
    [StockCode] TEXT NULL,
    [DataDate] TEXT NULL,
    [symbol] TEXT NULL,
    [exchange] TEXT NULL,
    [name] TEXT NULL,
    [fut_code] TEXT NULL,
    [multiplier] REAL NULL,
    [trade_unit] TEXT NULL,
    [per_unit] REAL NULL,
    [quote_unit] TEXT NULL,
    [quote_unit_desc] TEXT NULL,
    [d_mode_desc] TEXT NULL,
    [list_date] TEXT NULL,
    [delist_date] TEXT NULL,
    [d_month] TEXT NULL,
    [last_ddate] TEXT NULL,
    [trade_time_desc] TEXT NULL,
    [PayloadJson] TEXT NOT NULL DEFAULT '{}',
    [SyncedAtUtc] TEXT NOT NULL
);

CREATE INDEX IF NOT EXISTS [IX_fut_basic_StockCode] ON [fut_basic] ([StockCode]);
CREATE INDEX IF NOT EXISTS [IX_fut_basic_DataDate] ON [fut_basic] ([DataDate]);
