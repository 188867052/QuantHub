CREATE TABLE IF NOT EXISTS [fut_trade_param_dce] (
    [RowKey] TEXT NOT NULL CONSTRAINT [PK_fut_trade_param_dce] PRIMARY KEY,
    [StockCode] TEXT NULL,
    [DataDate] TEXT NULL,
    [exchange] TEXT NULL,
    [trade_type] TEXT NULL,
    [type] TEXT NULL,
    [spec_buy_rate] REAL NULL,
    [spec_buy] REAL NULL,
    [hedge_buy_rate] REAL NULL,
    [hedge_buy] REAL NULL,
    [rise_limit_rate] REAL NULL,
    [rise_limit] REAL NULL,
    [fall_limit] REAL NULL,
    [self_tot_buy_posi_quota] REAL NULL,
    [client_buy_posi_quota] REAL NULL,
    [self_tot_buy_posi_quota_ser_limit] REAL NULL,
    [client_buy_posi_quota_ser_limit] REAL NULL,
    [fut_code_limit] TEXT NULL,
    [variety_limit] TEXT NULL,
    [PayloadJson] TEXT NOT NULL DEFAULT '{}',
    [SyncedAtUtc] TEXT NOT NULL
);

CREATE INDEX IF NOT EXISTS [IX_fut_trade_param_dce_StockCode] ON [fut_trade_param_dce] ([StockCode]);
CREATE INDEX IF NOT EXISTS [IX_fut_trade_param_dce_DataDate] ON [fut_trade_param_dce] ([DataDate]);
