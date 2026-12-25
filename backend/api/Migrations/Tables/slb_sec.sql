IF OBJECT_ID(N'[dbo].[slb_sec]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[slb_sec] (
        [RowKey] nvarchar(450) NOT NULL,
        [StockCode] nvarchar(450) NULL,
        [DataDate] nvarchar(450) NULL,
        [name] nvarchar(max) NULL,
        [ope_inv] float NULL,
        [lent_qnt] float NULL,
        [cls_inv] float NULL,
        [end_bal] float NULL,
        [PayloadJson] nvarchar(max) NOT NULL DEFAULT N'{}',
        [SyncedAtUtc] nvarchar(max) NOT NULL,
        CONSTRAINT [PK_slb_sec] PRIMARY KEY ([RowKey])
    );
END;

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[slb_sec]', N'U') AND [name] = N'IX_slb_sec_StockCode')
CREATE INDEX [IX_slb_sec_StockCode] ON [dbo].[slb_sec] ([StockCode]);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[slb_sec]', N'U') AND [name] = N'IX_slb_sec_DataDate')
CREATE INDEX [IX_slb_sec_DataDate] ON [dbo].[slb_sec] ([DataDate]);
