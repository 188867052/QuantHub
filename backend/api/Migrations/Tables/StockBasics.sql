IF OBJECT_ID(N'[dbo].[StockBasics]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[StockBasics] (
        [TsCode] nvarchar(32) NOT NULL,
        [Symbol] nvarchar(32) NULL,
        [Name] nvarchar(64) NULL,
        [Area] nvarchar(64) NULL,
        [Industry] nvarchar(64) NULL,
        [Fullname] nvarchar(128) NULL,
        [Enname] nvarchar(128) NULL,
        [Cnspell] nvarchar(64) NULL,
        [Market] nvarchar(16) NULL,
        [Exchange] nvarchar(16) NULL,
        [CurrType] nvarchar(8) NULL,
        [ListStatus] nvarchar(4) NULL,
        [ListDate] nvarchar(8) NULL,
        [DelistDate] nvarchar(8) NULL,
        [IsHs] nvarchar(4) NULL,
        [ActName] nvarchar(128) NULL,
        [ActEntType] nvarchar(64) NULL,
        [SyncedAtUtc] datetime2 NOT NULL,
        CONSTRAINT [PK_StockBasics] PRIMARY KEY ([TsCode])
    );
END;

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[StockBasics]', N'U') AND [name] = N'IX_StockBasics_Name')
CREATE INDEX [IX_StockBasics_Name] ON [dbo].[StockBasics] ([Name]);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[StockBasics]', N'U') AND [name] = N'IX_StockBasics_ListStatus')
CREATE INDEX [IX_StockBasics_ListStatus] ON [dbo].[StockBasics] ([ListStatus]);
