CREATE TABLE IF NOT EXISTS [fut_settle] (
    [RowKey] TEXT NOT NULL CONSTRAINT [PK_fut_settle] PRIMARY KEY,
    [StockCode] TEXT NULL,
    [DataDate] TEXT NULL,
    [settle] REAL NULL,
    [trading_fee_rate] REAL NULL,
    [trading_fee] REAL NULL,
    [delivery_fee] REAL NULL,
    [b_hedging_margin_rate] REAL NULL,
    [s_hedging_margin_rate] REAL NULL,
    [long_margin_rate] REAL NULL,
    [short_margin_rate] REAL NULL,
    [offset_today_fee] REAL NULL,
    [exchange] TEXT NULL,
    [fee_unit] TEXT NULL,
    [fee_type] TEXT NULL,
    [PayloadJson] TEXT NOT NULL DEFAULT '{}',
    [SyncedAtUtc] TEXT NOT NULL
);

CREATE INDEX IF NOT EXISTS [IX_fut_settle_StockCode] ON [fut_settle] ([StockCode]);
CREATE INDEX IF NOT EXISTS [IX_fut_settle_DataDate] ON [fut_settle] ([DataDate]);
