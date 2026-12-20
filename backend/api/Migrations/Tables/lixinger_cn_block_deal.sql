CREATE TABLE IF NOT EXISTS [lixinger_cn_block_deal] (
    [RowKey] TEXT NOT NULL CONSTRAINT [PK_lixinger_cn_block_deal] PRIMARY KEY,
    [StockCode] TEXT NULL,
    [DataDate] TEXT NULL,
    [date] TEXT NULL,
    [buyBranch] TEXT NULL,
    [sellBranch] TEXT NULL,
    [tradingPrice] REAL NULL,
    [tradingVolume] INTEGER NULL,
    [tradingAmount] INTEGER NULL,
    [discountRate] REAL NULL,
    [PayloadJson] TEXT NOT NULL DEFAULT '{}',
    [SyncedAtUtc] TEXT NOT NULL
);

CREATE INDEX IF NOT EXISTS [IX_lixinger_cn_block_deal_StockCode] ON [lixinger_cn_block_deal] ([StockCode]);
CREATE INDEX IF NOT EXISTS [IX_lixinger_cn_block_deal_DataDate] ON [lixinger_cn_block_deal] ([DataDate]);
