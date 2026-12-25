IF OBJECT_ID(N'[dbo].[stk_limit]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[stk_limit] (
        [RowKey] nvarchar(450) NOT NULL,
        [StockCode] nvarchar(450) NULL,
        [DataDate] nvarchar(450) NULL,
        [pre_close] float NULL,
        [up_limit] float NULL,
        [down_limit] float NULL,
        [asset_type] nvarchar(max) NULL,
        [exchange] nvarchar(max) NULL,
        [PayloadJson] nvarchar(max) NOT NULL DEFAULT N'{}',
        [SyncedAtUtc] nvarchar(max) NOT NULL,
        CONSTRAINT [PK_stk_limit] PRIMARY KEY ([RowKey])
    );
END;

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[stk_limit]', N'U') AND [name] = N'IX_stk_limit_StockCode')
CREATE INDEX [IX_stk_limit_StockCode] ON [dbo].[stk_limit] ([StockCode]);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[stk_limit]', N'U') AND [name] = N'IX_stk_limit_DataDate')
CREATE INDEX [IX_stk_limit_DataDate] ON [dbo].[stk_limit] ([DataDate]);
