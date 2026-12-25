IF OBJECT_ID(N'[dbo].[StockSts]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[StockSts] (
        [TsCode] nvarchar(32) NOT NULL,
        [TradeDate] nvarchar(8) NOT NULL,
        [Name] nvarchar(64) NULL,
        [Type] nvarchar(16) NULL,
        [TypeName] nvarchar(32) NULL,
        [SyncedAtUtc] datetime2 NOT NULL,
        CONSTRAINT [PK_StockSts] PRIMARY KEY ([TsCode], [TradeDate])
    );
END;

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[StockSts]', N'U') AND [name] = N'IX_StockSts_TradeDate')
CREATE INDEX [IX_StockSts_TradeDate] ON [dbo].[StockSts] ([TradeDate]);
