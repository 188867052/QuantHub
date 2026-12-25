IF OBJECT_ID(N'[dbo].[slb_sec_detail]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[slb_sec_detail] (
        [RowKey] nvarchar(450) NOT NULL,
        [StockCode] nvarchar(450) NULL,
        [DataDate] nvarchar(450) NULL,
        [name] nvarchar(max) NULL,
        [tenor] nvarchar(max) NULL,
        [fee_rate] float NULL,
        [lent_qnt] float NULL,
        [PayloadJson] nvarchar(max) NOT NULL DEFAULT N'{}',
        [SyncedAtUtc] nvarchar(max) NOT NULL,
        CONSTRAINT [PK_slb_sec_detail] PRIMARY KEY ([RowKey])
    );
END;

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[slb_sec_detail]', N'U') AND [name] = N'IX_slb_sec_detail_StockCode')
CREATE INDEX [IX_slb_sec_detail_StockCode] ON [dbo].[slb_sec_detail] ([StockCode]);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[slb_sec_detail]', N'U') AND [name] = N'IX_slb_sec_detail_DataDate')
CREATE INDEX [IX_slb_sec_detail_DataDate] ON [dbo].[slb_sec_detail] ([DataDate]);
