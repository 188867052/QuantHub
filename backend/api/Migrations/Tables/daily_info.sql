IF OBJECT_ID(N'[dbo].[daily_info]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[daily_info] (
        [RowKey] nvarchar(450) NOT NULL,
        [StockCode] nvarchar(450) NULL,
        [DataDate] nvarchar(450) NULL,
        [ts_name] nvarchar(max) NULL,
        [com_count] bigint NULL,
        [total_share] float NULL,
        [float_share] float NULL,
        [total_mv] float NULL,
        [float_mv] float NULL,
        [amount] float NULL,
        [vol] float NULL,
        [trans_count] bigint NULL,
        [pe] float NULL,
        [tr] float NULL,
        [exchange] nvarchar(max) NULL,
        [PayloadJson] nvarchar(max) NOT NULL DEFAULT N'{}',
        [SyncedAtUtc] nvarchar(max) NOT NULL,
        CONSTRAINT [PK_daily_info] PRIMARY KEY ([RowKey])
    );
END;

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[daily_info]', N'U') AND [name] = N'IX_daily_info_StockCode')
CREATE INDEX [IX_daily_info_StockCode] ON [dbo].[daily_info] ([StockCode]);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[daily_info]', N'U') AND [name] = N'IX_daily_info_DataDate')
CREATE INDEX [IX_daily_info_DataDate] ON [dbo].[daily_info] ([DataDate]);
