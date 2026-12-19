CREATE TABLE IF NOT EXISTS [LixingerUsIndexTrackingFunds] (
    [IndexCode] TEXT NOT NULL,
    [StockCode] TEXT NOT NULL,
    [Name] TEXT NULL,
    [ShortName] TEXT NULL,
    [AreaCode] TEXT NULL,
    [Market] TEXT NULL,
    [Exchange] TEXT NULL,
    [ExchangeType] TEXT NULL,
    [AssetScale] REAL NULL,
    [SyncedAtUtc] TEXT NOT NULL,
    CONSTRAINT [PK_LixingerUsIndexTrackingFunds] PRIMARY KEY ([IndexCode], [StockCode])
);

CREATE INDEX IF NOT EXISTS [IX_LixingerUsIndexTrackingFunds_StockCode] ON [LixingerUsIndexTrackingFunds] ([StockCode]);
