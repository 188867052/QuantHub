IF OBJECT_ID(N'[dbo].[stk_holdernumber]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[stk_holdernumber] (
        [RowKey] nvarchar(450) NOT NULL,
        [StockCode] nvarchar(450) NULL,
        [DataDate] nvarchar(450) NULL,
        [ann_date] nvarchar(max) NULL,
        [end_date] nvarchar(max) NULL,
        [holder_num] bigint NULL,
        [PayloadJson] nvarchar(max) NOT NULL DEFAULT N'{}',
        [SyncedAtUtc] nvarchar(max) NOT NULL,
        CONSTRAINT [PK_stk_holdernumber] PRIMARY KEY ([RowKey])
    );
END;

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[stk_holdernumber]', N'U') AND [name] = N'IX_stk_holdernumber_StockCode')
CREATE INDEX [IX_stk_holdernumber_StockCode] ON [dbo].[stk_holdernumber] ([StockCode]);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[stk_holdernumber]', N'U') AND [name] = N'IX_stk_holdernumber_DataDate')
CREATE INDEX [IX_stk_holdernumber_DataDate] ON [dbo].[stk_holdernumber] ([DataDate]);
