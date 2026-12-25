IF OBJECT_ID(N'[dbo].[HsgtStocks]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[HsgtStocks] (
        [TsCode] nvarchar(32) NOT NULL,
        [TradeDate] nvarchar(8) NOT NULL,
        [Type] nvarchar(8) NOT NULL,
        [Name] nvarchar(64) NULL,
        [TypeName] nvarchar(32) NULL,
        [SyncedAtUtc] datetime2 NOT NULL,
        CONSTRAINT [PK_HsgtStocks] PRIMARY KEY ([TsCode], [TradeDate], [Type])
    );
END;

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[HsgtStocks]', N'U') AND [name] = N'IX_HsgtStocks_TradeDate')
CREATE INDEX [IX_HsgtStocks_TradeDate] ON [dbo].[HsgtStocks] ([TradeDate]);
