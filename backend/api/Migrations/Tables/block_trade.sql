CREATE TABLE IF NOT EXISTS [block_trade] (
    [RowKey] TEXT NOT NULL CONSTRAINT [PK_block_trade] PRIMARY KEY,
    [StockCode] TEXT NULL,
    [DataDate] TEXT NULL,
    [price] REAL NULL,
    [vol] REAL NULL,
    [amount] REAL NULL,
    [buyer] TEXT NULL,
    [seller] TEXT NULL,
    [PayloadJson] TEXT NOT NULL DEFAULT '{}',
    [SyncedAtUtc] TEXT NOT NULL
);

CREATE INDEX IF NOT EXISTS [IX_block_trade_StockCode] ON [block_trade] ([StockCode]);
CREATE INDEX IF NOT EXISTS [IX_block_trade_DataDate] ON [block_trade] ([DataDate]);
