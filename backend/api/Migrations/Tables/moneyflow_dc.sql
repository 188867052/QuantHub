CREATE TABLE IF NOT EXISTS [moneyflow_dc] (
    [RowKey] TEXT NOT NULL CONSTRAINT [PK_moneyflow_dc] PRIMARY KEY,
    [StockCode] TEXT NULL,
    [DataDate] TEXT NULL,
    [name] TEXT NULL,
    [pct_change] REAL NULL,
    [close] REAL NULL,
    [net_amount] REAL NULL,
    [net_amount_rate] REAL NULL,
    [buy_elg_amount] REAL NULL,
    [buy_elg_amount_rate] REAL NULL,
    [buy_lg_amount] REAL NULL,
    [buy_lg_amount_rate] REAL NULL,
    [buy_md_amount] REAL NULL,
    [buy_md_amount_rate] REAL NULL,
    [buy_sm_amount] REAL NULL,
    [buy_sm_amount_rate] REAL NULL,
    [PayloadJson] TEXT NOT NULL DEFAULT '{}',
    [SyncedAtUtc] TEXT NOT NULL
);

CREATE INDEX IF NOT EXISTS [IX_moneyflow_dc_StockCode] ON [moneyflow_dc] ([StockCode]);
CREATE INDEX IF NOT EXISTS [IX_moneyflow_dc_DataDate] ON [moneyflow_dc] ([DataDate]);
