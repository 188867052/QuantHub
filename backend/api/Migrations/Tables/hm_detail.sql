IF OBJECT_ID(N'[dbo].[hm_detail]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[hm_detail] (
        [RowKey] nvarchar(450) NOT NULL,
        [StockCode] nvarchar(450) NULL,
        [DataDate] nvarchar(450) NULL,
        [ts_name] nvarchar(max) NULL,
        [buy_amount] float NULL,
        [sell_amount] float NULL,
        [net_amount] float NULL,
        [hm_name] nvarchar(max) NULL,
        [hm_orgs] nvarchar(max) NULL,
        [tag] nvarchar(max) NULL,
        [PayloadJson] nvarchar(max) NOT NULL DEFAULT N'{}',
        [SyncedAtUtc] nvarchar(max) NOT NULL,
        CONSTRAINT [PK_hm_detail] PRIMARY KEY ([RowKey])
    );
END;

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[hm_detail]', N'U') AND [name] = N'IX_hm_detail_StockCode')
CREATE INDEX [IX_hm_detail_StockCode] ON [dbo].[hm_detail] ([StockCode]);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[hm_detail]', N'U') AND [name] = N'IX_hm_detail_DataDate')
CREATE INDEX [IX_hm_detail_DataDate] ON [dbo].[hm_detail] ([DataDate]);
