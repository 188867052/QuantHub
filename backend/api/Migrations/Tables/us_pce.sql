IF OBJECT_ID(N'[dbo].[us_pce]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[us_pce] (
        [RowKey] nvarchar(450) NOT NULL,
        [StockCode] nvarchar(450) NULL,
        [DataDate] nvarchar(450) NULL,
        [category] nvarchar(max) NULL,
        [unit] nvarchar(max) NULL,
        [value] float NULL,
        [PayloadJson] nvarchar(max) NOT NULL DEFAULT N'{}',
        [SyncedAtUtc] nvarchar(max) NOT NULL,
        CONSTRAINT [PK_us_pce] PRIMARY KEY ([RowKey])
    );
END;

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[us_pce]', N'U') AND [name] = N'IX_us_pce_StockCode')
CREATE INDEX [IX_us_pce_StockCode] ON [dbo].[us_pce] ([StockCode]);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[us_pce]', N'U') AND [name] = N'IX_us_pce_DataDate')
CREATE INDEX [IX_us_pce_DataDate] ON [dbo].[us_pce] ([DataDate]);
