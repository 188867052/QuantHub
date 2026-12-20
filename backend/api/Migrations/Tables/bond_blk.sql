CREATE TABLE IF NOT EXISTS [bond_blk] (
    [RowKey] TEXT NOT NULL CONSTRAINT [PK_bond_blk] PRIMARY KEY,
    [StockCode] TEXT NULL,
    [DataDate] TEXT NULL,
    [name] TEXT NULL,
    [price] REAL NULL,
    [vol] REAL NULL,
    [amount] REAL NULL,
    [PayloadJson] TEXT NOT NULL DEFAULT '{}',
    [SyncedAtUtc] TEXT NOT NULL
);

CREATE INDEX IF NOT EXISTS [IX_bond_blk_StockCode] ON [bond_blk] ([StockCode]);
CREATE INDEX IF NOT EXISTS [IX_bond_blk_DataDate] ON [bond_blk] ([DataDate]);
