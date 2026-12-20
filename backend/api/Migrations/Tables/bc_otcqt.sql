CREATE TABLE IF NOT EXISTS [bc_otcqt] (
    [RowKey] TEXT NOT NULL CONSTRAINT [PK_bc_otcqt] PRIMARY KEY,
    [StockCode] TEXT NULL,
    [DataDate] TEXT NULL,
    [qt_time] TEXT NULL,
    [bank] TEXT NULL,
    [name] TEXT NULL,
    [maturity] TEXT NULL,
    [remain_maturity] TEXT NULL,
    [bond_type] TEXT NULL,
    [coupon_rate] REAL NULL,
    [buy_price] REAL NULL,
    [sell_price] REAL NULL,
    [buy_yield] REAL NULL,
    [sell_yield] REAL NULL,
    [PayloadJson] TEXT NOT NULL DEFAULT '{}',
    [SyncedAtUtc] TEXT NOT NULL
);

CREATE INDEX IF NOT EXISTS [IX_bc_otcqt_StockCode] ON [bc_otcqt] ([StockCode]);
CREATE INDEX IF NOT EXISTS [IX_bc_otcqt_DataDate] ON [bc_otcqt] ([DataDate]);
