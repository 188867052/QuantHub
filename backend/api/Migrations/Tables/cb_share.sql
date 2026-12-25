IF OBJECT_ID(N'[dbo].[cb_share]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[cb_share] (
        [RowKey] nvarchar(450) NOT NULL,
        [StockCode] nvarchar(450) NULL,
        [DataDate] nvarchar(450) NULL,
        [bond_short_name] nvarchar(max) NULL,
        [publish_date] nvarchar(max) NULL,
        [end_date] nvarchar(max) NULL,
        [issue_size] float NULL,
        [convert_price_initial] float NULL,
        [convert_price] float NULL,
        [convert_val] float NULL,
        [convert_vol] float NULL,
        [convert_ratio] float NULL,
        [acc_convert_val] float NULL,
        [acc_convert_vol] float NULL,
        [acc_convert_ratio] float NULL,
        [remain_size] float NULL,
        [total_shares] float NULL,
        [PayloadJson] nvarchar(max) NOT NULL DEFAULT N'{}',
        [SyncedAtUtc] nvarchar(max) NOT NULL,
        CONSTRAINT [PK_cb_share] PRIMARY KEY ([RowKey])
    );
END;

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[cb_share]', N'U') AND [name] = N'IX_cb_share_StockCode')
CREATE INDEX [IX_cb_share_StockCode] ON [dbo].[cb_share] ([StockCode]);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[cb_share]', N'U') AND [name] = N'IX_cb_share_DataDate')
CREATE INDEX [IX_cb_share_DataDate] ON [dbo].[cb_share] ([DataDate]);
