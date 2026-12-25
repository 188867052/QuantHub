IF OBJECT_ID(N'[dbo].[suspend_d]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[suspend_d] (
        [RowKey] nvarchar(450) NOT NULL,
        [StockCode] nvarchar(450) NULL,
        [DataDate] nvarchar(450) NULL,
        [suspend_timing] nvarchar(max) NULL,
        [suspend_type] nvarchar(max) NULL,
        [PayloadJson] nvarchar(max) NOT NULL DEFAULT N'{}',
        [SyncedAtUtc] nvarchar(max) NOT NULL,
        CONSTRAINT [PK_suspend_d] PRIMARY KEY ([RowKey])
    );
END;

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[suspend_d]', N'U') AND [name] = N'IX_suspend_d_StockCode')
CREATE INDEX [IX_suspend_d_StockCode] ON [dbo].[suspend_d] ([StockCode]);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[suspend_d]', N'U') AND [name] = N'IX_suspend_d_DataDate')
CREATE INDEX [IX_suspend_d_DataDate] ON [dbo].[suspend_d] ([DataDate]);
