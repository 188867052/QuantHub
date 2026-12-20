CREATE TABLE IF NOT EXISTS [moneyflow_ths] (
    [RowKey] TEXT NOT NULL CONSTRAINT [PK_moneyflow_ths] PRIMARY KEY,
    [StockCode] TEXT NULL,
    [DataDate] TEXT NULL,
    [name] TEXT NULL,
    [pct_change] REAL NULL,
    [latest] REAL NULL,
    [net_amount] REAL NULL,
    [net_d5_amount] REAL NULL,
    [buy_lg_amount] REAL NULL,
    [buy_lg_amount_rate] REAL NULL,
    [buy_md_amount] REAL NULL,
    [buy_md_amount_rate] REAL NULL,
    [buy_sm_amount] REAL NULL,
    [buy_sm_amount_rate] REAL NULL,
    [PayloadJson] TEXT NOT NULL DEFAULT '{}',
    [SyncedAtUtc] TEXT NOT NULL
);

CREATE INDEX IF NOT EXISTS [IX_moneyflow_ths_StockCode] ON [moneyflow_ths] ([StockCode]);
CREATE INDEX IF NOT EXISTS [IX_moneyflow_ths_DataDate] ON [moneyflow_ths] ([DataDate]);
