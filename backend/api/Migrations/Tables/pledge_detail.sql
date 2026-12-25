IF OBJECT_ID(N'[dbo].[pledge_detail]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[pledge_detail] (
        [RowKey] nvarchar(450) NOT NULL,
        [StockCode] nvarchar(450) NULL,
        [DataDate] nvarchar(450) NULL,
        [ann_date] nvarchar(max) NULL,
        [holder_name] nvarchar(max) NULL,
        [pledge_amount] float NULL,
        [start_date] nvarchar(max) NULL,
        [end_date] nvarchar(max) NULL,
        [is_release] nvarchar(max) NULL,
        [release_date] nvarchar(max) NULL,
        [pledgor] nvarchar(max) NULL,
        [holding_amount] float NULL,
        [pledged_amount] float NULL,
        [p_total_ratio] float NULL,
        [h_total_ratio] float NULL,
        [is_buyback] nvarchar(max) NULL,
        [PayloadJson] nvarchar(max) NOT NULL DEFAULT N'{}',
        [SyncedAtUtc] nvarchar(max) NOT NULL,
        CONSTRAINT [PK_pledge_detail] PRIMARY KEY ([RowKey])
    );
END;

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[pledge_detail]', N'U') AND [name] = N'IX_pledge_detail_StockCode')
CREATE INDEX [IX_pledge_detail_StockCode] ON [dbo].[pledge_detail] ([StockCode]);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[pledge_detail]', N'U') AND [name] = N'IX_pledge_detail_DataDate')
CREATE INDEX [IX_pledge_detail_DataDate] ON [dbo].[pledge_detail] ([DataDate]);
