IF OBJECT_ID(N'[dbo].[lixinger_cn_shareholders_num]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[lixinger_cn_shareholders_num] (
        [RowKey] nvarchar(450) NOT NULL,
        [StockCode] nvarchar(450) NULL,
        [DataDate] nvarchar(450) NULL,
        [date] nvarchar(max) NULL,
        [num] bigint NULL,
        [total] bigint NULL,
        [shareholdersNumberChangeRate] float NULL,
        [spc] float NULL,
        [PayloadJson] nvarchar(max) NOT NULL DEFAULT N'{}',
        [SyncedAtUtc] nvarchar(max) NOT NULL,
        CONSTRAINT [PK_lixinger_cn_shareholders_num] PRIMARY KEY ([RowKey])
    );
END;

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[lixinger_cn_shareholders_num]', N'U') AND [name] = N'IX_lixinger_cn_shareholders_num_StockCode')
CREATE INDEX [IX_lixinger_cn_shareholders_num_StockCode] ON [dbo].[lixinger_cn_shareholders_num] ([StockCode]);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[lixinger_cn_shareholders_num]', N'U') AND [name] = N'IX_lixinger_cn_shareholders_num_DataDate')
CREATE INDEX [IX_lixinger_cn_shareholders_num_DataDate] ON [dbo].[lixinger_cn_shareholders_num] ([DataDate]);
