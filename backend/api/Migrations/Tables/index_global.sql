IF OBJECT_ID(N'[dbo].[index_global]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[index_global] (
        [RowKey] nvarchar(450) NOT NULL,
        [StockCode] nvarchar(450) NULL,
        [DataDate] nvarchar(450) NULL,
        [open] float NULL,
        [close] float NULL,
        [high] float NULL,
        [low] float NULL,
        [pre_close] float NULL,
        [change] float NULL,
        [pct_chg] float NULL,
        [swing] float NULL,
        [vol] float NULL,
        [amount] float NULL,
        [PayloadJson] nvarchar(max) NOT NULL DEFAULT N'{}',
        [SyncedAtUtc] nvarchar(max) NOT NULL,
        CONSTRAINT [PK_index_global] PRIMARY KEY ([RowKey])
    );
END;

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[index_global]', N'U') AND [name] = N'IX_index_global_StockCode')
CREATE INDEX [IX_index_global_StockCode] ON [dbo].[index_global] ([StockCode]);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[index_global]', N'U') AND [name] = N'IX_index_global_DataDate')
CREATE INDEX [IX_index_global_DataDate] ON [dbo].[index_global] ([DataDate]);
