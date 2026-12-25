IF OBJECT_ID(N'[dbo].[lixinger_cn_indices]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[lixinger_cn_indices] (
        [RowKey] nvarchar(450) NOT NULL,
        [StockCode] nvarchar(450) NULL,
        [DataDate] nvarchar(450) NULL,
        [areaCode] nvarchar(max) NULL,
        [source] nvarchar(max) NULL,
        [name] nvarchar(max) NULL,
        [PayloadJson] nvarchar(max) NOT NULL DEFAULT N'{}',
        [SyncedAtUtc] nvarchar(max) NOT NULL,
        CONSTRAINT [PK_lixinger_cn_indices] PRIMARY KEY ([RowKey])
    );
END;

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[lixinger_cn_indices]', N'U') AND [name] = N'IX_lixinger_cn_indices_StockCode')
CREATE INDEX [IX_lixinger_cn_indices_StockCode] ON [dbo].[lixinger_cn_indices] ([StockCode]);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[lixinger_cn_indices]', N'U') AND [name] = N'IX_lixinger_cn_indices_DataDate')
CREATE INDEX [IX_lixinger_cn_indices_DataDate] ON [dbo].[lixinger_cn_indices] ([DataDate]);
