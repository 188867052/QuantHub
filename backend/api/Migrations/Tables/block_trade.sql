IF OBJECT_ID(N'[dbo].[block_trade]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[block_trade] (
        [RowKey] nvarchar(450) NOT NULL,
        [StockCode] nvarchar(450) NULL,
        [DataDate] nvarchar(450) NULL,
        [price] float NULL,
        [vol] float NULL,
        [amount] float NULL,
        [buyer] nvarchar(max) NULL,
        [seller] nvarchar(max) NULL,
        [PayloadJson] nvarchar(max) NOT NULL DEFAULT N'{}',
        [SyncedAtUtc] nvarchar(max) NOT NULL,
        CONSTRAINT [PK_block_trade] PRIMARY KEY ([RowKey])
    );
END;

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[block_trade]', N'U') AND [name] = N'IX_block_trade_StockCode')
CREATE INDEX [IX_block_trade_StockCode] ON [dbo].[block_trade] ([StockCode]);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[block_trade]', N'U') AND [name] = N'IX_block_trade_DataDate')
CREATE INDEX [IX_block_trade_DataDate] ON [dbo].[block_trade] ([DataDate]);
