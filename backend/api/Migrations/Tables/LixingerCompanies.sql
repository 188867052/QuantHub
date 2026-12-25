IF OBJECT_ID(N'[dbo].[LixingerCompanies]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[LixingerCompanies] (
        [StockCode] nvarchar(16) NOT NULL,
        [Name] nvarchar(100) NULL,
        [Market] nvarchar(max) NULL,
        [Exchange] nvarchar(16) NULL,
        [AreaCode] nvarchar(max) NULL,
        [FsTableType] nvarchar(max) NULL,
        [IpoDate] nvarchar(max) NULL,
        [MutualMarketFlag] bit NOT NULL DEFAULT 0,
        [MarginTradingFlag] bit NOT NULL DEFAULT 0,
        [MutualMarkets] nvarchar(max) NULL,
        [SyncedAtUtc] datetime2 NOT NULL,
        CONSTRAINT [PK_LixingerCompanies] PRIMARY KEY ([StockCode])
    );
END;

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[LixingerCompanies]', N'U') AND [name] = N'IX_LixingerCompanies_Exchange')
CREATE INDEX [IX_LixingerCompanies_Exchange] ON [dbo].[LixingerCompanies] ([Exchange]);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[LixingerCompanies]', N'U') AND [name] = N'IX_LixingerCompanies_Name')
CREATE INDEX [IX_LixingerCompanies_Name] ON [dbo].[LixingerCompanies] ([Name]);
