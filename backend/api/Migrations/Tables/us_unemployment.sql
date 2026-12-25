IF OBJECT_ID(N'[dbo].[us_unemployment]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[us_unemployment] (
        [RowKey] nvarchar(450) NOT NULL,
        [StockCode] nvarchar(450) NULL,
        [DataDate] nvarchar(450) NULL,
        [category] nvarchar(max) NULL,
        [frequency] nvarchar(max) NULL,
        [unit] nvarchar(max) NULL,
        [value] float NULL,
        [PayloadJson] nvarchar(max) NOT NULL DEFAULT N'{}',
        [SyncedAtUtc] nvarchar(max) NOT NULL,
        CONSTRAINT [PK_us_unemployment] PRIMARY KEY ([RowKey])
    );
END;

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[us_unemployment]', N'U') AND [name] = N'IX_us_unemployment_StockCode')
CREATE INDEX [IX_us_unemployment_StockCode] ON [dbo].[us_unemployment] ([StockCode]);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[us_unemployment]', N'U') AND [name] = N'IX_us_unemployment_DataDate')
CREATE INDEX [IX_us_unemployment_DataDate] ON [dbo].[us_unemployment] ([DataDate]);
