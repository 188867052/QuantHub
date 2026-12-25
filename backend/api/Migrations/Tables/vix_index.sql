IF OBJECT_ID(N'[dbo].[vix_index]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[vix_index] (
        [RowKey] nvarchar(450) NOT NULL,
        [StockCode] nvarchar(450) NULL,
        [DataDate] nvarchar(450) NULL,
        [high] nvarchar(max) NULL,
        [low] nvarchar(max) NULL,
        [open] nvarchar(max) NULL,
        [close] nvarchar(max) NULL,
        [pct_change] nvarchar(max) NULL,
        [PayloadJson] nvarchar(max) NOT NULL DEFAULT N'{}',
        [SyncedAtUtc] nvarchar(max) NOT NULL,
        CONSTRAINT [PK_vix_index] PRIMARY KEY ([RowKey])
    );
END;

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[vix_index]', N'U') AND [name] = N'IX_vix_index_StockCode')
CREATE INDEX [IX_vix_index_StockCode] ON [dbo].[vix_index] ([StockCode]);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[vix_index]', N'U') AND [name] = N'IX_vix_index_DataDate')
CREATE INDEX [IX_vix_index_DataDate] ON [dbo].[vix_index] ([DataDate]);
