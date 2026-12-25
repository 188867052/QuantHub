IF OBJECT_ID(N'[dbo].[index_monthly]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[index_monthly] (
        [RowKey] nvarchar(450) NOT NULL,
        [StockCode] nvarchar(450) NULL,
        [DataDate] nvarchar(450) NULL,
        [close] float NULL,
        [open] float NULL,
        [high] float NULL,
        [low] float NULL,
        [pre_close] float NULL,
        [change] float NULL,
        [pct_chg] float NULL,
        [vol] float NULL,
        [amount] float NULL,
        [PayloadJson] nvarchar(max) NOT NULL DEFAULT N'{}',
        [SyncedAtUtc] nvarchar(max) NOT NULL,
        CONSTRAINT [PK_index_monthly] PRIMARY KEY ([RowKey])
    );
END;

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[index_monthly]', N'U') AND [name] = N'IX_index_monthly_StockCode')
CREATE INDEX [IX_index_monthly_StockCode] ON [dbo].[index_monthly] ([StockCode]);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[index_monthly]', N'U') AND [name] = N'IX_index_monthly_DataDate')
CREATE INDEX [IX_index_monthly_DataDate] ON [dbo].[index_monthly] ([DataDate]);
