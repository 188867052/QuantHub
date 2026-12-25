IF OBJECT_ID(N'[dbo].[sz_daily_info]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[sz_daily_info] (
        [RowKey] nvarchar(450) NOT NULL,
        [StockCode] nvarchar(450) NULL,
        [DataDate] nvarchar(450) NULL,
        [count] bigint NULL,
        [amount] float NULL,
        [vol] bigint NULL,
        [total_share] float NULL,
        [total_mv] float NULL,
        [float_share] float NULL,
        [float_mv] float NULL,
        [PayloadJson] nvarchar(max) NOT NULL DEFAULT N'{}',
        [SyncedAtUtc] nvarchar(max) NOT NULL,
        CONSTRAINT [PK_sz_daily_info] PRIMARY KEY ([RowKey])
    );
END;

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[sz_daily_info]', N'U') AND [name] = N'IX_sz_daily_info_StockCode')
CREATE INDEX [IX_sz_daily_info_StockCode] ON [dbo].[sz_daily_info] ([StockCode]);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[sz_daily_info]', N'U') AND [name] = N'IX_sz_daily_info_DataDate')
CREATE INDEX [IX_sz_daily_info_DataDate] ON [dbo].[sz_daily_info] ([DataDate]);
