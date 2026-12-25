IF OBJECT_ID(N'[dbo].[StockCompanies]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[StockCompanies] (
        [TsCode] nvarchar(32) NOT NULL,
        [ComName] nvarchar(200) NULL,
        [ComId] nvarchar(64) NULL,
        [Exchange] nvarchar(16) NULL,
        [Chairman] nvarchar(64) NULL,
        [Manager] nvarchar(64) NULL,
        [Secretary] nvarchar(64) NULL,
        [RegCapital] float NULL,
        [SetupDate] nvarchar(8) NULL,
        [Province] nvarchar(32) NULL,
        [City] nvarchar(32) NULL,
        [Introduction] nvarchar(max) NULL,
        [Website] nvarchar(200) NULL,
        [Email] nvarchar(200) NULL,
        [Office] nvarchar(200) NULL,
        [Employees] int NULL,
        [MainBusiness] nvarchar(max) NULL,
        [BusinessScope] nvarchar(max) NULL,
        [SyncedAtUtc] datetime2 NOT NULL,
        CONSTRAINT [PK_StockCompanies] PRIMARY KEY ([TsCode])
    );
END;

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[StockCompanies]', N'U') AND [name] = N'IX_StockCompanies_Exchange')
CREATE INDEX [IX_StockCompanies_Exchange] ON [dbo].[StockCompanies] ([Exchange]);
