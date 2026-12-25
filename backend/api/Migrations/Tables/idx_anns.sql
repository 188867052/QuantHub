IF OBJECT_ID(N'[dbo].[idx_anns]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[idx_anns] (
        [RowKey] nvarchar(450) NOT NULL,
        [StockCode] nvarchar(450) NULL,
        [DataDate] nvarchar(450) NULL,
        [ann_date] nvarchar(max) NULL,
        [title] nvarchar(max) NULL,
        [url] nvarchar(max) NULL,
        [source] nvarchar(max) NULL,
        [type] nvarchar(max) NULL,
        [PayloadJson] nvarchar(max) NOT NULL DEFAULT N'{}',
        [SyncedAtUtc] nvarchar(max) NOT NULL,
        CONSTRAINT [PK_idx_anns] PRIMARY KEY ([RowKey])
    );
END;

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[idx_anns]', N'U') AND [name] = N'IX_idx_anns_StockCode')
CREATE INDEX [IX_idx_anns_StockCode] ON [dbo].[idx_anns] ([StockCode]);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[idx_anns]', N'U') AND [name] = N'IX_idx_anns_DataDate')
CREATE INDEX [IX_idx_anns_DataDate] ON [dbo].[idx_anns] ([DataDate]);
