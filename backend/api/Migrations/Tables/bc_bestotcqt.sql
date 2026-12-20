CREATE TABLE IF NOT EXISTS [bc_bestotcqt] (
    [RowKey] TEXT NOT NULL CONSTRAINT [PK_bc_bestotcqt] PRIMARY KEY,
    [StockCode] TEXT NULL,
    [DataDate] TEXT NULL,
    [name] TEXT NULL,
    [remain_maturity] TEXT NULL,
    [bond_type] TEXT NULL,
    [best_buy_bank] TEXT NULL,
    [best_buy_yield] REAL NULL,
    [best_buy_price] REAL NULL,
    [best_sell_bank] TEXT NULL,
    [best_sell_yield] REAL NULL,
    [best_sell_price] REAL NULL,
    [PayloadJson] TEXT NOT NULL DEFAULT '{}',
    [SyncedAtUtc] TEXT NOT NULL
);

CREATE INDEX IF NOT EXISTS [IX_bc_bestotcqt_StockCode] ON [bc_bestotcqt] ([StockCode]);
CREATE INDEX IF NOT EXISTS [IX_bc_bestotcqt_DataDate] ON [bc_bestotcqt] ([DataDate]);
