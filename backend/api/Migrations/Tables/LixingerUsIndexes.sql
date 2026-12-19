CREATE TABLE IF NOT EXISTS [LixingerUsIndexes] (
    [StockCode] TEXT NOT NULL CONSTRAINT [PK_LixingerUsIndexes] PRIMARY KEY,
    [Name] TEXT NULL,
    [AreaCode] TEXT NULL,
    [Market] TEXT NULL,
    [Currency] TEXT NULL,
    [FsTableType] TEXT NULL,
    [Source] TEXT NULL,
    [LaunchDate] TEXT NULL,
    [CalculationMethod] TEXT NULL,
    [SyncedAtUtc] TEXT NOT NULL
);

CREATE INDEX IF NOT EXISTS [IX_LixingerUsIndexes_Name] ON [LixingerUsIndexes] ([Name]);
