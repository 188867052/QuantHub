IF OBJECT_ID(N'[dbo].[LixingerUsIndexTrackingFunds]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[LixingerUsIndexTrackingFunds] (
        [IndexCode] nvarchar(16) NOT NULL,
        [StockCode] nvarchar(16) NOT NULL,
        [Name] nvarchar(200) NULL,
        [ShortName] nvarchar(100) NULL,
        [AreaCode] nvarchar(max) NULL,
        [Market] nvarchar(max) NULL,
        [Exchange] nvarchar(max) NULL,
        [ExchangeType] nvarchar(max) NULL,
        [AssetScale] float NULL,
        [SyncedAtUtc] datetime2 NOT NULL,
        CONSTRAINT [PK_LixingerUsIndexTrackingFunds] PRIMARY KEY ([IndexCode], [StockCode])
    );
END;

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[LixingerUsIndexTrackingFunds]', N'U') AND [name] = N'IX_LixingerUsIndexTrackingFunds_StockCode')
CREATE INDEX [IX_LixingerUsIndexTrackingFunds_StockCode] ON [dbo].[LixingerUsIndexTrackingFunds] ([StockCode]);
