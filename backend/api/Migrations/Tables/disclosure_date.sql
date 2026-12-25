IF OBJECT_ID(N'[dbo].[disclosure_date]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[disclosure_date] (
        [RowKey] nvarchar(450) NOT NULL,
        [StockCode] nvarchar(450) NULL,
        [DataDate] nvarchar(450) NULL,
        [ann_date] nvarchar(max) NULL,
        [end_date] nvarchar(max) NULL,
        [pre_date] nvarchar(max) NULL,
        [actual_date] nvarchar(max) NULL,
        [modify_date] nvarchar(max) NULL,
        [PayloadJson] nvarchar(max) NOT NULL DEFAULT N'{}',
        [SyncedAtUtc] nvarchar(max) NOT NULL,
        CONSTRAINT [PK_disclosure_date] PRIMARY KEY ([RowKey])
    );
END;

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[disclosure_date]', N'U') AND [name] = N'IX_disclosure_date_StockCode')
CREATE INDEX [IX_disclosure_date_StockCode] ON [dbo].[disclosure_date] ([StockCode]);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[disclosure_date]', N'U') AND [name] = N'IX_disclosure_date_DataDate')
CREATE INDEX [IX_disclosure_date_DataDate] ON [dbo].[disclosure_date] ([DataDate]);
