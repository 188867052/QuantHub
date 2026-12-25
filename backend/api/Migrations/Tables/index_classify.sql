IF OBJECT_ID(N'[dbo].[index_classify]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[index_classify] (
        [RowKey] nvarchar(450) NOT NULL,
        [StockCode] nvarchar(450) NULL,
        [DataDate] nvarchar(450) NULL,
        [index_code] nvarchar(max) NULL,
        [industry_name] nvarchar(max) NULL,
        [parent_code] nvarchar(max) NULL,
        [level] nvarchar(max) NULL,
        [industry_code] nvarchar(max) NULL,
        [is_pub] nvarchar(max) NULL,
        [src] nvarchar(max) NULL,
        [PayloadJson] nvarchar(max) NOT NULL DEFAULT N'{}',
        [SyncedAtUtc] nvarchar(max) NOT NULL,
        CONSTRAINT [PK_index_classify] PRIMARY KEY ([RowKey])
    );
END;

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[index_classify]', N'U') AND [name] = N'IX_index_classify_StockCode')
CREATE INDEX [IX_index_classify_StockCode] ON [dbo].[index_classify] ([StockCode]);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[index_classify]', N'U') AND [name] = N'IX_index_classify_DataDate')
CREATE INDEX [IX_index_classify_DataDate] ON [dbo].[index_classify] ([DataDate]);
