IF OBJECT_ID(N'[dbo].[lixinger_cn_announcement]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[lixinger_cn_announcement] (
        [RowKey] nvarchar(450) NOT NULL,
        [StockCode] nvarchar(450) NULL,
        [DataDate] nvarchar(450) NULL,
        [linkUrl] nvarchar(max) NULL,
        [date] nvarchar(max) NULL,
        [linkText] nvarchar(max) NULL,
        [linkType] nvarchar(max) NULL,
        [types] nvarchar(max) NULL,
        [PayloadJson] nvarchar(max) NOT NULL DEFAULT N'{}',
        [SyncedAtUtc] nvarchar(max) NOT NULL,
        CONSTRAINT [PK_lixinger_cn_announcement] PRIMARY KEY ([RowKey])
    );
END;

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[lixinger_cn_announcement]', N'U') AND [name] = N'IX_lixinger_cn_announcement_StockCode')
CREATE INDEX [IX_lixinger_cn_announcement_StockCode] ON [dbo].[lixinger_cn_announcement] ([StockCode]);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[lixinger_cn_announcement]', N'U') AND [name] = N'IX_lixinger_cn_announcement_DataDate')
CREATE INDEX [IX_lixinger_cn_announcement_DataDate] ON [dbo].[lixinger_cn_announcement] ([DataDate]);
