CREATE TABLE IF NOT EXISTS [fut_holding] (
    [RowKey] TEXT NOT NULL CONSTRAINT [PK_fut_holding] PRIMARY KEY,
    [StockCode] TEXT NULL,
    [DataDate] TEXT NULL,
    [symbol] TEXT NULL,
    [broker] TEXT NULL,
    [vol] INTEGER NULL,
    [vol_chg] INTEGER NULL,
    [long_hld] INTEGER NULL,
    [long_chg] INTEGER NULL,
    [short_hld] INTEGER NULL,
    [short_chg] INTEGER NULL,
    [exchange] TEXT NULL,
    [PayloadJson] TEXT NOT NULL DEFAULT '{}',
    [SyncedAtUtc] TEXT NOT NULL
);

CREATE INDEX IF NOT EXISTS [IX_fut_holding_StockCode] ON [fut_holding] ([StockCode]);
CREATE INDEX IF NOT EXISTS [IX_fut_holding_DataDate] ON [fut_holding] ([DataDate]);
