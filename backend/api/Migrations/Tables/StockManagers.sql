IF OBJECT_ID(N'[dbo].[StockManagers]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[StockManagers] (
        [TsCode] nvarchar(32) NOT NULL,
        [AnnDate] nvarchar(8) NOT NULL,
        [Name] nvarchar(64) NOT NULL,
        [Title] nvarchar(200) NOT NULL,
        [BeginDate] nvarchar(8) NOT NULL,
        [Gender] nvarchar(8) NULL,
        [Lev] nvarchar(64) NULL,
        [Edu] nvarchar(64) NULL,
        [National] nvarchar(32) NULL,
        [Birthday] nvarchar(16) NULL,
        [EndDate] nvarchar(8) NULL,
        [Resume] nvarchar(max) NULL,
        [SyncedAtUtc] datetime2 NOT NULL,
        CONSTRAINT [PK_StockManagers] PRIMARY KEY ([TsCode], [AnnDate], [Name], [Title], [BeginDate])
    );
END;

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[StockManagers]', N'U') AND [name] = N'IX_StockManagers_Name')
CREATE INDEX [IX_StockManagers_Name] ON [dbo].[StockManagers] ([Name]);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[StockManagers]', N'U') AND [name] = N'IX_StockManagers_AnnDate')
CREATE INDEX [IX_StockManagers_AnnDate] ON [dbo].[StockManagers] ([AnnDate]);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[StockManagers]', N'U') AND [name] = N'IX_StockManagers_Lev')
CREATE INDEX [IX_StockManagers_Lev] ON [dbo].[StockManagers] ([Lev]);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[StockManagers]', N'U') AND [name] = N'IX_StockManagers_Gender')
CREATE INDEX [IX_StockManagers_Gender] ON [dbo].[StockManagers] ([Gender]);
