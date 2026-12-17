CREATE TABLE IF NOT EXISTS [StockPremarkets] (
    [TradeDate] TEXT NOT NULL,
    [TsCode] TEXT NOT NULL,
    [TotalShare] REAL NULL,
    [FloatShare] REAL NULL,
    [PreClose] REAL NULL,
    [UpLimit] REAL NULL,
    [DownLimit] REAL NULL,
    [SyncedAtUtc] TEXT NOT NULL,
    CONSTRAINT [PK_StockPremarkets] PRIMARY KEY ([TradeDate], [TsCode])
);

CREATE INDEX IF NOT EXISTS [IX_StockPremarkets_TsCode] ON [StockPremarkets] ([TsCode]);
