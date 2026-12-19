CREATE TABLE IF NOT EXISTS [LixingerCompanies] (
    [StockCode] TEXT NOT NULL CONSTRAINT [PK_LixingerCompanies] PRIMARY KEY,
    [Name] TEXT NULL,
    [Market] TEXT NULL,
    [Exchange] TEXT NULL,
    [AreaCode] TEXT NULL,
    [FsTableType] TEXT NULL,
    [IpoDate] TEXT NULL,
    [MutualMarketFlag] INTEGER NOT NULL DEFAULT 0,
    [MarginTradingFlag] INTEGER NOT NULL DEFAULT 0,
    [MutualMarkets] TEXT NULL,
    [SyncedAtUtc] TEXT NOT NULL
);

CREATE INDEX IF NOT EXISTS [IX_LixingerCompanies_Exchange] ON [LixingerCompanies] ([Exchange]);
CREATE INDEX IF NOT EXISTS [IX_LixingerCompanies_Name] ON [LixingerCompanies] ([Name]);
