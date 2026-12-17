CREATE TABLE IF NOT EXISTS [StockRewards] (
    [TsCode] TEXT NOT NULL,
    [EndDate] TEXT NOT NULL,
    [Name] TEXT NOT NULL,
    [Title] TEXT NOT NULL,
    [AnnDate] TEXT NULL,
    [Reward] REAL NULL,
    [HoldVol] REAL NULL,
    [SyncedAtUtc] TEXT NOT NULL,
    CONSTRAINT [PK_StockRewards] PRIMARY KEY ([TsCode], [EndDate], [Name], [Title])
);

CREATE INDEX IF NOT EXISTS [IX_StockRewards_EndDate] ON [StockRewards] ([EndDate]);
