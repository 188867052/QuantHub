IF OBJECT_ID(N'[dbo].[LixingerUsIndexes]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[LixingerUsIndexes] (
        [StockCode] nvarchar(16) NOT NULL,
        [Name] nvarchar(100) NULL,
        [AreaCode] nvarchar(max) NULL,
        [Market] nvarchar(max) NULL,
        [Currency] nvarchar(max) NULL,
        [FsTableType] nvarchar(max) NULL,
        [Source] nvarchar(max) NULL,
        [LaunchDate] nvarchar(max) NULL,
        [CalculationMethod] nvarchar(max) NULL,
        [SyncedAtUtc] datetime2 NOT NULL,
        CONSTRAINT [PK_LixingerUsIndexes] PRIMARY KEY ([StockCode])
    );
END;

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[LixingerUsIndexes]', N'U') AND [name] = N'IX_LixingerUsIndexes_Name')
CREATE INDEX [IX_LixingerUsIndexes_Name] ON [dbo].[LixingerUsIndexes] ([Name]);
