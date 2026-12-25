IF OBJECT_ID(N'[dbo].[margin_secs]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[margin_secs] (
        [RowKey] nvarchar(450) NOT NULL,
        [StockCode] nvarchar(450) NULL,
        [DataDate] nvarchar(450) NULL,
        [name] nvarchar(max) NULL,
        [exchange] nvarchar(max) NULL,
        [PayloadJson] nvarchar(max) NOT NULL DEFAULT N'{}',
        [SyncedAtUtc] nvarchar(max) NOT NULL,
        CONSTRAINT [PK_margin_secs] PRIMARY KEY ([RowKey])
    );
END;

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[margin_secs]', N'U') AND [name] = N'IX_margin_secs_StockCode')
CREATE INDEX [IX_margin_secs_StockCode] ON [dbo].[margin_secs] ([StockCode]);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[margin_secs]', N'U') AND [name] = N'IX_margin_secs_DataDate')
CREATE INDEX [IX_margin_secs_DataDate] ON [dbo].[margin_secs] ([DataDate]);
