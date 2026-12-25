IF OBJECT_ID(N'[dbo].[tdx_index]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[tdx_index] (
        [RowKey] nvarchar(450) NOT NULL,
        [StockCode] nvarchar(450) NULL,
        [DataDate] nvarchar(450) NULL,
        [name] nvarchar(max) NULL,
        [idx_type] nvarchar(max) NULL,
        [idx_count] bigint NULL,
        [total_share] float NULL,
        [float_share] float NULL,
        [total_mv] float NULL,
        [float_mv] float NULL,
        [PayloadJson] nvarchar(max) NOT NULL DEFAULT N'{}',
        [SyncedAtUtc] nvarchar(max) NOT NULL,
        CONSTRAINT [PK_tdx_index] PRIMARY KEY ([RowKey])
    );
END;

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[tdx_index]', N'U') AND [name] = N'IX_tdx_index_StockCode')
CREATE INDEX [IX_tdx_index_StockCode] ON [dbo].[tdx_index] ([StockCode]);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[tdx_index]', N'U') AND [name] = N'IX_tdx_index_DataDate')
CREATE INDEX [IX_tdx_index_DataDate] ON [dbo].[tdx_index] ([DataDate]);
