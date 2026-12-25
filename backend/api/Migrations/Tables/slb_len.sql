IF OBJECT_ID(N'[dbo].[slb_len]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[slb_len] (
        [RowKey] nvarchar(450) NOT NULL,
        [StockCode] nvarchar(450) NULL,
        [DataDate] nvarchar(450) NULL,
        [ob] float NULL,
        [auc_amount] float NULL,
        [repo_amount] float NULL,
        [repay_amount] float NULL,
        [cb] float NULL,
        [PayloadJson] nvarchar(max) NOT NULL DEFAULT N'{}',
        [SyncedAtUtc] nvarchar(max) NOT NULL,
        CONSTRAINT [PK_slb_len] PRIMARY KEY ([RowKey])
    );
END;

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[slb_len]', N'U') AND [name] = N'IX_slb_len_StockCode')
CREATE INDEX [IX_slb_len_StockCode] ON [dbo].[slb_len] ([StockCode]);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[slb_len]', N'U') AND [name] = N'IX_slb_len_DataDate')
CREATE INDEX [IX_slb_len_DataDate] ON [dbo].[slb_len] ([DataDate]);
