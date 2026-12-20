CREATE TABLE IF NOT EXISTS [opt_mkt_m] (
    [RowKey] TEXT NOT NULL CONSTRAINT [PK_opt_mkt_m] PRIMARY KEY,
    [StockCode] TEXT NULL,
    [DataDate] TEXT NULL,
    [month] TEXT NULL,
    [underlying_name] TEXT NULL,
    [exchange] TEXT NULL,
    [contract_num] TEXT NULL,
    [total_amount] REAL NULL,
    [total_vol] REAL NULL,
    [call_vol] REAL NULL,
    [put_vol] REAL NULL,
    [put_call_vol_ratio] REAL NULL,
    [oi_total] REAL NULL,
    [oi_call] REAL NULL,
    [oi_put] REAL NULL,
    [put_call_oi_ratio] REAL NULL,
    [PayloadJson] TEXT NOT NULL DEFAULT '{}',
    [SyncedAtUtc] TEXT NOT NULL
);

CREATE INDEX IF NOT EXISTS [IX_opt_mkt_m_StockCode] ON [opt_mkt_m] ([StockCode]);
CREATE INDEX IF NOT EXISTS [IX_opt_mkt_m_DataDate] ON [opt_mkt_m] ([DataDate]);
