IF OBJECT_ID(N'[dbo].[top10_floatholders]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[top10_floatholders] (
        [RowKey] nvarchar(450) NOT NULL,
        [StockCode] nvarchar(450) NULL,
        [DataDate] nvarchar(450) NULL,
        [ann_date] nvarchar(max) NULL,
        [end_date] nvarchar(max) NULL,
        [holder_name] nvarchar(max) NULL,
        [hold_amount] float NULL,
        [hold_ratio] float NULL,
        [hold_float_ratio] float NULL,
        [hold_change] float NULL,
        [holder_type] nvarchar(max) NULL,
        [PayloadJson] nvarchar(max) NOT NULL DEFAULT N'{}',
        [SyncedAtUtc] nvarchar(max) NOT NULL,
        CONSTRAINT [PK_top10_floatholders] PRIMARY KEY ([RowKey])
    );
END;

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[top10_floatholders]', N'U') AND [name] = N'IX_top10_floatholders_StockCode')
CREATE INDEX [IX_top10_floatholders_StockCode] ON [dbo].[top10_floatholders] ([StockCode]);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[top10_floatholders]', N'U') AND [name] = N'IX_top10_floatholders_DataDate')
CREATE INDEX [IX_top10_floatholders_DataDate] ON [dbo].[top10_floatholders] ([DataDate]);
