CREATE TABLE IF NOT EXISTS [HsgtStocks] (
    [TsCode] TEXT NOT NULL,
    [TradeDate] TEXT NOT NULL,
    [Type] TEXT NOT NULL,
    [Name] TEXT NULL,
    [TypeName] TEXT NULL,
    [SyncedAtUtc] TEXT NOT NULL,
    CONSTRAINT [PK_HsgtStocks] PRIMARY KEY ([TsCode], [TradeDate], [Type])
);

CREATE INDEX IF NOT EXISTS [IX_HsgtStocks_TradeDate] ON [HsgtStocks] ([TradeDate]);
