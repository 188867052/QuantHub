IF OBJECT_ID(N'[dbo].[stk_high_shock]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[stk_high_shock] (
        [RowKey] nvarchar(450) NOT NULL,
        [StockCode] nvarchar(450) NULL,
        [DataDate] nvarchar(450) NULL,
        [name] nvarchar(max) NULL,
        [trade_market] nvarchar(max) NULL,
        [reason] nvarchar(max) NULL,
        [period] nvarchar(max) NULL,
        [PayloadJson] nvarchar(max) NOT NULL DEFAULT N'{}',
        [SyncedAtUtc] nvarchar(max) NOT NULL,
        CONSTRAINT [PK_stk_high_shock] PRIMARY KEY ([RowKey])
    );
END;

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[stk_high_shock]', N'U') AND [name] = N'IX_stk_high_shock_StockCode')
CREATE INDEX [IX_stk_high_shock_StockCode] ON [dbo].[stk_high_shock] ([StockCode]);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[stk_high_shock]', N'U') AND [name] = N'IX_stk_high_shock_DataDate')
CREATE INDEX [IX_stk_high_shock_DataDate] ON [dbo].[stk_high_shock] ([DataDate]);
