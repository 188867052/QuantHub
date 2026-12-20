CREATE TABLE IF NOT EXISTS [opt_basic] (
    [RowKey] TEXT NOT NULL CONSTRAINT [PK_opt_basic] PRIMARY KEY,
    [StockCode] TEXT NULL,
    [DataDate] TEXT NULL,
    [symbol] TEXT NULL,
    [exchange] TEXT NULL,
    [name] TEXT NULL,
    [per_unit] TEXT NULL,
    [opt_code] TEXT NULL,
    [opt_type] TEXT NULL,
    [call_put] TEXT NULL,
    [exercise_type] TEXT NULL,
    [exercise_price] REAL NULL,
    [opt_multiplier] REAL NULL,
    [s_month] TEXT NULL,
    [maturity_date] TEXT NULL,
    [list_price] REAL NULL,
    [list_date] TEXT NULL,
    [delist_date] TEXT NULL,
    [last_edate] TEXT NULL,
    [last_ddate] TEXT NULL,
    [quote_unit] TEXT NULL,
    [min_price_chg] TEXT NULL,
    [PayloadJson] TEXT NOT NULL DEFAULT '{}',
    [SyncedAtUtc] TEXT NOT NULL
);

CREATE INDEX IF NOT EXISTS [IX_opt_basic_StockCode] ON [opt_basic] ([StockCode]);
CREATE INDEX IF NOT EXISTS [IX_opt_basic_DataDate] ON [opt_basic] ([DataDate]);
