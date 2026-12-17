CREATE TABLE IF NOT EXISTS [StockSts] (
    [TsCode] TEXT NOT NULL,
    [TradeDate] TEXT NOT NULL,
    [Name] TEXT NULL,
    [Type] TEXT NULL,
    [TypeName] TEXT NULL,
    [SyncedAtUtc] TEXT NOT NULL,
    CONSTRAINT [PK_StockSts] PRIMARY KEY ([TsCode], [TradeDate])
);

CREATE INDEX IF NOT EXISTS [IX_StockSts_TradeDate] ON [StockSts] ([TradeDate]);
