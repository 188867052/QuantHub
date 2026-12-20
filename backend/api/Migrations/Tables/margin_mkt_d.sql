CREATE TABLE IF NOT EXISTS [margin_mkt_d] (
    [RowKey] TEXT NOT NULL CONSTRAINT [PK_margin_mkt_d] PRIMARY KEY,
    [StockCode] TEXT NULL,
    [DataDate] TEXT NULL,
    [fin_balance] REAL NULL,
    [sec_balance] REAL NULL,
    [total_balance] REAL NULL,
    [balance_ratio] REAL NULL,
    [fin_buy_amt] REAL NULL,
    [sec_sell_amt] REAL NULL,
    [total_trade_amt] REAL NULL,
    [trade_amt_ratio] REAL NULL,
    [broker_num] TEXT NULL,
    [branch_num] TEXT NULL,
    [individual_investor_num] TEXT NULL,
    [institution_investor_num] TEXT NULL,
    [trading_investor_num] TEXT NULL,
    [debt_investor_num] TEXT NULL,
    [collateral_sec_mcap] REAL NULL,
    [collateral_cash] REAL NULL,
    [collateral_total] REAL NULL,
    [maintenance_ratio] REAL NULL,
    [PayloadJson] TEXT NOT NULL DEFAULT '{}',
    [SyncedAtUtc] TEXT NOT NULL
);

CREATE INDEX IF NOT EXISTS [IX_margin_mkt_d_StockCode] ON [margin_mkt_d] ([StockCode]);
CREATE INDEX IF NOT EXISTS [IX_margin_mkt_d_DataDate] ON [margin_mkt_d] ([DataDate]);
