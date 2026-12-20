CREATE TABLE IF NOT EXISTS [bond_blk_detail] (
    [RowKey] TEXT NOT NULL CONSTRAINT [PK_bond_blk_detail] PRIMARY KEY,
    [StockCode] TEXT NULL,
    [DataDate] TEXT NULL,
    [name] TEXT NULL,
    [price] REAL NULL,
    [vol] REAL NULL,
    [amount] REAL NULL,
    [buy_dp] TEXT NULL,
    [sell_dp] TEXT NULL,
    [PayloadJson] TEXT NOT NULL DEFAULT '{}',
    [SyncedAtUtc] TEXT NOT NULL
);

CREATE INDEX IF NOT EXISTS [IX_bond_blk_detail_StockCode] ON [bond_blk_detail] ([StockCode]);
CREATE INDEX IF NOT EXISTS [IX_bond_blk_detail_DataDate] ON [bond_blk_detail] ([DataDate]);
