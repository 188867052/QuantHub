IF OBJECT_ID(N'[dbo].[lixinger_cn_inquiry]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[lixinger_cn_inquiry] (
        [RowKey] nvarchar(450) NOT NULL,
        [StockCode] nvarchar(450) NULL,
        [DataDate] nvarchar(450) NULL,
        [date] nvarchar(max) NULL,
        [type] nvarchar(max) NULL,
        [displayTypeText] nvarchar(max) NULL,
        [linkUrl] nvarchar(max) NULL,
        [linkType] nvarchar(max) NULL,
        [PayloadJson] nvarchar(max) NOT NULL DEFAULT N'{}',
        [SyncedAtUtc] nvarchar(max) NOT NULL,
        CONSTRAINT [PK_lixinger_cn_inquiry] PRIMARY KEY ([RowKey])
    );
END;

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[lixinger_cn_inquiry]', N'U') AND [name] = N'IX_lixinger_cn_inquiry_StockCode')
CREATE INDEX [IX_lixinger_cn_inquiry_StockCode] ON [dbo].[lixinger_cn_inquiry] ([StockCode]);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[lixinger_cn_inquiry]', N'U') AND [name] = N'IX_lixinger_cn_inquiry_DataDate')
CREATE INDEX [IX_lixinger_cn_inquiry_DataDate] ON [dbo].[lixinger_cn_inquiry] ([DataDate]);
