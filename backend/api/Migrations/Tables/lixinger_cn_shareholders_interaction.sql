IF OBJECT_ID(N'[dbo].[lixinger_cn_shareholders_interaction]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[lixinger_cn_shareholders_interaction] (
        [RowKey] nvarchar(450) NOT NULL,
        [StockCode] nvarchar(450) NULL,
        [DataDate] nvarchar(450) NULL,
        [publishUser] nvarchar(max) NULL,
        [publishContent] nvarchar(max) NULL,
        [declarationDate] nvarchar(max) NULL,
        [replyContent] nvarchar(max) NULL,
        [date] nvarchar(max) NULL,
        [PayloadJson] nvarchar(max) NOT NULL DEFAULT N'{}',
        [SyncedAtUtc] nvarchar(max) NOT NULL,
        CONSTRAINT [PK_lixinger_cn_shareholders_interaction] PRIMARY KEY ([RowKey])
    );
END;

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[lixinger_cn_shareholders_interaction]', N'U') AND [name] = N'IX_lixinger_cn_shareholders_interaction_StockCode')
CREATE INDEX [IX_lixinger_cn_shareholders_interaction_StockCode] ON [dbo].[lixinger_cn_shareholders_interaction] ([StockCode]);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[lixinger_cn_shareholders_interaction]', N'U') AND [name] = N'IX_lixinger_cn_shareholders_interaction_DataDate')
CREATE INDEX [IX_lixinger_cn_shareholders_interaction_DataDate] ON [dbo].[lixinger_cn_shareholders_interaction] ([DataDate]);
