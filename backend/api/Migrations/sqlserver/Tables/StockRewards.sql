IF OBJECT_ID(N'[dbo].[StockRewards]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[StockRewards] (
        [TsCode] nvarchar(32) NOT NULL,
        [EndDate] nvarchar(8) NOT NULL,
        [Name] nvarchar(64) NOT NULL,
        [Title] nvarchar(200) NOT NULL,
        [AnnDate] nvarchar(8) NULL,
        [Reward] float NULL,
        [HoldVol] float NULL,
        [SyncedAtUtc] datetime2 NOT NULL,
        CONSTRAINT [PK_StockRewards] PRIMARY KEY ([TsCode], [EndDate], [Name], [Title])
    );
END;

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [name] = N'IX_StockRewards_EndDate' AND [object_id] = OBJECT_ID(N'[dbo].[StockRewards]'))
    CREATE INDEX [IX_StockRewards_EndDate] ON [dbo].[StockRewards] ([EndDate]);
