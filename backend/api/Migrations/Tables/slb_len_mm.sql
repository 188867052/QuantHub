IF OBJECT_ID(N'[dbo].[slb_len_mm]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[slb_len_mm] (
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
        CONSTRAINT [PK_slb_len_mm] PRIMARY KEY ([RowKey])
    );
END;

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[slb_len_mm]', N'U') AND [name] = N'IX_slb_len_mm_StockCode')
CREATE INDEX [IX_slb_len_mm_StockCode] ON [dbo].[slb_len_mm] ([StockCode]);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[slb_len_mm]', N'U') AND [name] = N'IX_slb_len_mm_DataDate')
CREATE INDEX [IX_slb_len_mm_DataDate] ON [dbo].[slb_len_mm] ([DataDate]);
