IF OBJECT_ID(N'[dbo].[fut_inv_weekly]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[fut_inv_weekly] (
        [RowKey] nvarchar(450) NOT NULL,
        [StockCode] nvarchar(450) NULL,
        [DataDate] nvarchar(450) NULL,
        [fut_name] nvarchar(max) NULL,
        [exchange] nvarchar(max) NULL,
        [area] nvarchar(max) NULL,
        [warehouse] nvarchar(max) NULL,
        [grade] nvarchar(max) NULL,
        [pre_total] float NULL,
        [pre_futures] float NULL,
        [cur_total] float NULL,
        [cur_futures] float NULL,
        [chg_total] float NULL,
        [chg_futures] float NULL,
        [pre_capacity] float NULL,
        [cur_capacity] float NULL,
        [chg_capacity] float NULL,
        [unit] nvarchar(max) NULL,
        [PayloadJson] nvarchar(max) NOT NULL DEFAULT N'{}',
        [SyncedAtUtc] nvarchar(max) NOT NULL,
        CONSTRAINT [PK_fut_inv_weekly] PRIMARY KEY ([RowKey])
    );
END;

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[fut_inv_weekly]', N'U') AND [name] = N'IX_fut_inv_weekly_StockCode')
CREATE INDEX [IX_fut_inv_weekly_StockCode] ON [dbo].[fut_inv_weekly] ([StockCode]);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[fut_inv_weekly]', N'U') AND [name] = N'IX_fut_inv_weekly_DataDate')
CREATE INDEX [IX_fut_inv_weekly_DataDate] ON [dbo].[fut_inv_weekly] ([DataDate]);
