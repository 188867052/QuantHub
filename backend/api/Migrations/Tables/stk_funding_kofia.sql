CREATE TABLE IF NOT EXISTS [stk_funding_kofia] (
    [RowKey] TEXT NOT NULL CONSTRAINT [PK_stk_funding_kofia] PRIMARY KEY,
    [StockCode] TEXT NULL,
    [DataDate] TEXT NULL,
    [investor_deposits] REAL NULL,
    [investor_deposits_deriv] REAL NULL,
    [rp_sales_balance] REAL NULL,
    [brokerage_receivables] REAL NULL,
    [liquidated_amount] REAL NULL,
    [liq_to_recv_ratio] REAL NULL,
    [PayloadJson] TEXT NOT NULL DEFAULT '{}',
    [SyncedAtUtc] TEXT NOT NULL
);

CREATE INDEX IF NOT EXISTS [IX_stk_funding_kofia_StockCode] ON [stk_funding_kofia] ([StockCode]);
CREATE INDEX IF NOT EXISTS [IX_stk_funding_kofia_DataDate] ON [stk_funding_kofia] ([DataDate]);
