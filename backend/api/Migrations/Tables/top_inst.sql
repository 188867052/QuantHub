CREATE TABLE IF NOT EXISTS [top_inst] (
    [RowKey] TEXT NOT NULL CONSTRAINT [PK_top_inst] PRIMARY KEY,
    [StockCode] TEXT NULL,
    [DataDate] TEXT NULL,
    [exalter] TEXT NULL,
    [side] TEXT NULL,
    [buy] REAL NULL,
    [buy_rate] REAL NULL,
    [sell] REAL NULL,
    [sell_rate] REAL NULL,
    [net_buy] REAL NULL,
    [reason] TEXT NULL,
    [PayloadJson] TEXT NOT NULL DEFAULT '{}',
    [SyncedAtUtc] TEXT NOT NULL
);

CREATE INDEX IF NOT EXISTS [IX_top_inst_StockCode] ON [top_inst] ([StockCode]);
CREATE INDEX IF NOT EXISTS [IX_top_inst_DataDate] ON [top_inst] ([DataDate]);
