CREATE TABLE IF NOT EXISTS [opt_undl] (
    [RowKey] TEXT NOT NULL CONSTRAINT [PK_opt_undl] PRIMARY KEY,
    [StockCode] TEXT NULL,
    [DataDate] TEXT NULL,
    [undl_code] TEXT NULL,
    [ulacode] TEXT NULL,
    [undl_name] TEXT NULL,
    [opt_name] TEXT NULL,
    [effect_date] TEXT NULL,
    [out_date] TEXT NULL,
    [exchange] TEXT NULL,
    [call_put] TEXT NULL,
    [opt_type] TEXT NULL,
    [contract_size] REAL NULL,
    [order_unit] TEXT NULL,
    [expire_month_rule] TEXT NULL,
    [strike_rule] TEXT NULL,
    [exercise_type] TEXT NULL,
    [settle_type] TEXT NULL,
    [exercise_date_desc] TEXT NULL,
    [trade_time_desc] TEXT NULL,
    [tick] REAL NULL,
    [price_limit_rule] TEXT NULL,
    [opt_status] TEXT NULL,
    [contract_size_unit] TEXT NULL,
    [PayloadJson] TEXT NOT NULL DEFAULT '{}',
    [SyncedAtUtc] TEXT NOT NULL
);

CREATE INDEX IF NOT EXISTS [IX_opt_undl_StockCode] ON [opt_undl] ([StockCode]);
CREATE INDEX IF NOT EXISTS [IX_opt_undl_DataDate] ON [opt_undl] ([DataDate]);
