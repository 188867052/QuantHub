IF OBJECT_ID(N'[dbo].[gz_index]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[gz_index] (
        [RowKey] nvarchar(450) NOT NULL,
        [StockCode] nvarchar(450) NULL,
        [DataDate] nvarchar(450) NULL,
        [d10_rate] float NULL,
        [m1_rate] float NULL,
        [m3_rate] float NULL,
        [m6_rate] float NULL,
        [m12_rate] float NULL,
        [long_rate] float NULL,
        [PayloadJson] nvarchar(max) NOT NULL DEFAULT N'{}',
        [SyncedAtUtc] nvarchar(max) NOT NULL,
        CONSTRAINT [PK_gz_index] PRIMARY KEY ([RowKey])
    );
END;

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[gz_index]', N'U') AND [name] = N'IX_gz_index_StockCode')
CREATE INDEX [IX_gz_index_StockCode] ON [dbo].[gz_index] ([StockCode]);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[gz_index]', N'U') AND [name] = N'IX_gz_index_DataDate')
CREATE INDEX [IX_gz_index_DataDate] ON [dbo].[gz_index] ([DataDate]);
