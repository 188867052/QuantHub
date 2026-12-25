IF OBJECT_ID(N'[dbo].[dc_index]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[dc_index] (
        [RowKey] nvarchar(450) NOT NULL,
        [StockCode] nvarchar(450) NULL,
        [DataDate] nvarchar(450) NULL,
        [name] nvarchar(max) NULL,
        [leading] nvarchar(max) NULL,
        [leading_code] nvarchar(max) NULL,
        [pct_change] float NULL,
        [leading_pct] float NULL,
        [total_mv] float NULL,
        [turnover_rate] float NULL,
        [up_num] bigint NULL,
        [down_num] bigint NULL,
        [idx_type] nvarchar(max) NULL,
        [level] nvarchar(max) NULL,
        [PayloadJson] nvarchar(max) NOT NULL DEFAULT N'{}',
        [SyncedAtUtc] nvarchar(max) NOT NULL,
        CONSTRAINT [PK_dc_index] PRIMARY KEY ([RowKey])
    );
END;

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[dc_index]', N'U') AND [name] = N'IX_dc_index_StockCode')
CREATE INDEX [IX_dc_index_StockCode] ON [dbo].[dc_index] ([StockCode]);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[dc_index]', N'U') AND [name] = N'IX_dc_index_DataDate')
CREATE INDEX [IX_dc_index_DataDate] ON [dbo].[dc_index] ([DataDate]);
