IF OBJECT_ID(N'[dbo].[us_ppi]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[us_ppi] (
        [RowKey] nvarchar(450) NOT NULL,
        [StockCode] nvarchar(450) NULL,
        [DataDate] nvarchar(450) NULL,
        [category] nvarchar(max) NULL,
        [unit] nvarchar(max) NULL,
        [value] float NULL,
        [PayloadJson] nvarchar(max) NOT NULL DEFAULT N'{}',
        [SyncedAtUtc] nvarchar(max) NOT NULL,
        CONSTRAINT [PK_us_ppi] PRIMARY KEY ([RowKey])
    );
END;

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[us_ppi]', N'U') AND [name] = N'IX_us_ppi_StockCode')
CREATE INDEX [IX_us_ppi_StockCode] ON [dbo].[us_ppi] ([StockCode]);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[us_ppi]', N'U') AND [name] = N'IX_us_ppi_DataDate')
CREATE INDEX [IX_us_ppi_DataDate] ON [dbo].[us_ppi] ([DataDate]);
