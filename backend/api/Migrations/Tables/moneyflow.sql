CREATE TABLE IF NOT EXISTS [moneyflow] (
    [RowKey] TEXT NOT NULL CONSTRAINT [PK_moneyflow] PRIMARY KEY,
    [StockCode] TEXT NULL,
    [DataDate] TEXT NULL,
    [buy_sm_vol] INTEGER NULL,
    [buy_sm_amount] REAL NULL,
    [sell_sm_vol] INTEGER NULL,
    [sell_sm_amount] REAL NULL,
    [buy_md_vol] INTEGER NULL,
    [buy_md_amount] REAL NULL,
    [sell_md_vol] INTEGER NULL,
    [sell_md_amount] REAL NULL,
    [buy_lg_vol] INTEGER NULL,
    [buy_lg_amount] REAL NULL,
    [sell_lg_vol] INTEGER NULL,
    [sell_lg_amount] REAL NULL,
    [buy_elg_vol] INTEGER NULL,
    [buy_elg_amount] REAL NULL,
    [sell_elg_vol] INTEGER NULL,
    [sell_elg_amount] REAL NULL,
    [net_mf_vol] INTEGER NULL,
    [net_mf_amount] REAL NULL,
    [PayloadJson] TEXT NOT NULL DEFAULT '{}',
    [SyncedAtUtc] TEXT NOT NULL
);

CREATE INDEX IF NOT EXISTS [IX_moneyflow_StockCode] ON [moneyflow] ([StockCode]);
CREATE INDEX IF NOT EXISTS [IX_moneyflow_DataDate] ON [moneyflow] ([DataDate]);
