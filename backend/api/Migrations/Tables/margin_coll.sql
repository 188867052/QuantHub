IF OBJECT_ID(N'[dbo].[margin_coll]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[margin_coll] (
        [RowKey] nvarchar(450) NOT NULL,
        [StockCode] nvarchar(450) NULL,
        [DataDate] nvarchar(450) NULL,
        [seq_no] bigint NULL,
        [name] nvarchar(max) NULL,
        [pre_qty] float NULL,
        [change_qty] float NULL,
        [qty] float NULL,
        [guar_mcap] float NULL,
        [total_mcap] float NULL,
        [guar_ratio] float NULL,
        [PayloadJson] nvarchar(max) NOT NULL DEFAULT N'{}',
        [SyncedAtUtc] nvarchar(max) NOT NULL,
        CONSTRAINT [PK_margin_coll] PRIMARY KEY ([RowKey])
    );
END;

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[margin_coll]', N'U') AND [name] = N'IX_margin_coll_StockCode')
CREATE INDEX [IX_margin_coll_StockCode] ON [dbo].[margin_coll] ([StockCode]);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[margin_coll]', N'U') AND [name] = N'IX_margin_coll_DataDate')
CREATE INDEX [IX_margin_coll_DataDate] ON [dbo].[margin_coll] ([DataDate]);
