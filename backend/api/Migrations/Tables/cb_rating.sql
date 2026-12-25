IF OBJECT_ID(N'[dbo].[cb_rating]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[cb_rating] (
        [RowKey] nvarchar(450) NOT NULL,
        [StockCode] nvarchar(450) NULL,
        [DataDate] nvarchar(450) NULL,
        [ann_date] nvarchar(max) NULL,
        [rating_date] nvarchar(max) NULL,
        [rating_com_name] nvarchar(max) NULL,
        [rating_way] nvarchar(max) NULL,
        [rating_type] nvarchar(max) NULL,
        [rating] nvarchar(max) NULL,
        [rating_outlook] nvarchar(max) NULL,
        [PayloadJson] nvarchar(max) NOT NULL DEFAULT N'{}',
        [SyncedAtUtc] nvarchar(max) NOT NULL,
        CONSTRAINT [PK_cb_rating] PRIMARY KEY ([RowKey])
    );
END;

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[cb_rating]', N'U') AND [name] = N'IX_cb_rating_StockCode')
CREATE INDEX [IX_cb_rating_StockCode] ON [dbo].[cb_rating] ([StockCode]);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[cb_rating]', N'U') AND [name] = N'IX_cb_rating_DataDate')
CREATE INDEX [IX_cb_rating_DataDate] ON [dbo].[cb_rating] ([DataDate]);
