CREATE TABLE IF NOT EXISTS [sge_basic] (
    [RowKey] TEXT NOT NULL CONSTRAINT [PK_sge_basic] PRIMARY KEY,
    [StockCode] TEXT NULL,
    [DataDate] TEXT NULL,
    [ts_name] TEXT NULL,
    [trade_type] TEXT NULL,
    [t_unit] REAL NULL,
    [p_unit] REAL NULL,
    [min_change] REAL NULL,
    [price_limit] REAL NULL,
    [min_vol] INTEGER NULL,
    [max_vol] INTEGER NULL,
    [trade_mode] TEXT NULL,
    [margin_rate] REAL NULL,
    [liq_rate] REAL NULL,
    [trade_time] TEXT NULL,
    [list_date] TEXT NULL,
    [PayloadJson] TEXT NOT NULL DEFAULT '{}',
    [SyncedAtUtc] TEXT NOT NULL
);

CREATE INDEX IF NOT EXISTS [IX_sge_basic_StockCode] ON [sge_basic] ([StockCode]);
CREATE INDEX IF NOT EXISTS [IX_sge_basic_DataDate] ON [sge_basic] ([DataDate]);
