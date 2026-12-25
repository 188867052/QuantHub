IF OBJECT_ID(N'[dbo].[share_float]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[share_float] (
        [RowKey] nvarchar(450) NOT NULL,
        [StockCode] nvarchar(450) NULL,
        [DataDate] nvarchar(450) NULL,
        [ann_date] nvarchar(max) NULL,
        [float_date] nvarchar(max) NULL,
        [float_share] float NULL,
        [float_ratio] float NULL,
        [holder_name] nvarchar(max) NULL,
        [share_type] nvarchar(max) NULL,
        [PayloadJson] nvarchar(max) NOT NULL DEFAULT N'{}',
        [SyncedAtUtc] nvarchar(max) NOT NULL,
        CONSTRAINT [PK_share_float] PRIMARY KEY ([RowKey])
    );
END;

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[share_float]', N'U') AND [name] = N'IX_share_float_StockCode')
CREATE INDEX [IX_share_float_StockCode] ON [dbo].[share_float] ([StockCode]);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[share_float]', N'U') AND [name] = N'IX_share_float_DataDate')
CREATE INDEX [IX_share_float_DataDate] ON [dbo].[share_float] ([DataDate]);
