IF OBJECT_ID(N'[dbo].[stk_account]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[stk_account] (
        [RowKey] nvarchar(450) NOT NULL,
        [StockCode] nvarchar(450) NULL,
        [DataDate] nvarchar(450) NULL,
        [weekly_new] float NULL,
        [total] float NULL,
        [weekly_hold] float NULL,
        [weekly_trade] float NULL,
        [PayloadJson] nvarchar(max) NOT NULL DEFAULT N'{}',
        [SyncedAtUtc] nvarchar(max) NOT NULL,
        CONSTRAINT [PK_stk_account] PRIMARY KEY ([RowKey])
    );
END;

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[stk_account]', N'U') AND [name] = N'IX_stk_account_StockCode')
CREATE INDEX [IX_stk_account_StockCode] ON [dbo].[stk_account] ([StockCode]);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[stk_account]', N'U') AND [name] = N'IX_stk_account_DataDate')
CREATE INDEX [IX_stk_account_DataDate] ON [dbo].[stk_account] ([DataDate]);
