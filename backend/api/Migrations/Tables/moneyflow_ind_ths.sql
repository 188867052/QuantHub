CREATE TABLE IF NOT EXISTS [moneyflow_ind_ths] (
    [RowKey] TEXT NOT NULL CONSTRAINT [PK_moneyflow_ind_ths] PRIMARY KEY,
    [StockCode] TEXT NULL,
    [DataDate] TEXT NULL,
    [industry] TEXT NULL,
    [lead_stock] TEXT NULL,
    [close] REAL NULL,
    [pct_change] REAL NULL,
    [company_num] INTEGER NULL,
    [pct_change_stock] REAL NULL,
    [close_price] REAL NULL,
    [net_buy_amount] REAL NULL,
    [net_sell_amount] REAL NULL,
    [net_amount] REAL NULL,
    [PayloadJson] TEXT NOT NULL DEFAULT '{}',
    [SyncedAtUtc] TEXT NOT NULL
);

CREATE INDEX IF NOT EXISTS [IX_moneyflow_ind_ths_StockCode] ON [moneyflow_ind_ths] ([StockCode]);
CREATE INDEX IF NOT EXISTS [IX_moneyflow_ind_ths_DataDate] ON [moneyflow_ind_ths] ([DataDate]);
