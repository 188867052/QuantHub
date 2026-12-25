IF OBJECT_ID(N'[dbo].[cb_rate]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[cb_rate] (
        [RowKey] nvarchar(450) NOT NULL,
        [StockCode] nvarchar(450) NULL,
        [DataDate] nvarchar(450) NULL,
        [rate_freq] bigint NULL,
        [rate_start_date] nvarchar(max) NULL,
        [rate_end_date] nvarchar(max) NULL,
        [coupon_rate] float NULL,
        [PayloadJson] nvarchar(max) NOT NULL DEFAULT N'{}',
        [SyncedAtUtc] nvarchar(max) NOT NULL,
        CONSTRAINT [PK_cb_rate] PRIMARY KEY ([RowKey])
    );
END;

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[cb_rate]', N'U') AND [name] = N'IX_cb_rate_StockCode')
CREATE INDEX [IX_cb_rate_StockCode] ON [dbo].[cb_rate] ([StockCode]);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[cb_rate]', N'U') AND [name] = N'IX_cb_rate_DataDate')
CREATE INDEX [IX_cb_rate_DataDate] ON [dbo].[cb_rate] ([DataDate]);
