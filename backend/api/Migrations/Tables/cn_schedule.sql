IF OBJECT_ID(N'[dbo].[cn_schedule]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[cn_schedule] (
        [RowKey] nvarchar(450) NOT NULL,
        [StockCode] nvarchar(450) NULL,
        [DataDate] nvarchar(450) NULL,
        [month] nvarchar(max) NULL,
        [publish_date] nvarchar(max) NULL,
        [title] nvarchar(max) NULL,
        [issuing_org] nvarchar(max) NULL,
        [data_api] nvarchar(max) NULL,
        [PayloadJson] nvarchar(max) NOT NULL DEFAULT N'{}',
        [SyncedAtUtc] nvarchar(max) NOT NULL,
        CONSTRAINT [PK_cn_schedule] PRIMARY KEY ([RowKey])
    );
END;

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[cn_schedule]', N'U') AND [name] = N'IX_cn_schedule_StockCode')
CREATE INDEX [IX_cn_schedule_StockCode] ON [dbo].[cn_schedule] ([StockCode]);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[cn_schedule]', N'U') AND [name] = N'IX_cn_schedule_DataDate')
CREATE INDEX [IX_cn_schedule_DataDate] ON [dbo].[cn_schedule] ([DataDate]);
