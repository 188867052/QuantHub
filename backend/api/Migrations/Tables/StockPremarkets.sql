IF OBJECT_ID(N'[dbo].[StockPremarkets]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[StockPremarkets] (
        [TradeDate] nvarchar(8) NOT NULL,
        [TsCode] nvarchar(32) NOT NULL,
        [TotalShare] float NULL,
        [FloatShare] float NULL,
        [PreClose] float NULL,
        [UpLimit] float NULL,
        [DownLimit] float NULL,
        [SyncedAtUtc] datetime2 NOT NULL,
        CONSTRAINT [PK_StockPremarkets] PRIMARY KEY ([TradeDate], [TsCode])
    );
END;

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[StockPremarkets]', N'U') AND [name] = N'IX_StockPremarkets_TsCode')
CREATE INDEX [IX_StockPremarkets_TsCode] ON [dbo].[StockPremarkets] ([TsCode]);
