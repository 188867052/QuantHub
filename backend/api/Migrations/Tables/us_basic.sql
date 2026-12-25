IF OBJECT_ID(N'[dbo].[us_basic]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[us_basic] (
        [RowKey] nvarchar(450) NOT NULL,
        [StockCode] nvarchar(450) NULL,
        [DataDate] nvarchar(450) NULL,
        [name] nvarchar(max) NULL,
        [enname] nvarchar(max) NULL,
        [classify] nvarchar(max) NULL,
        [list_status] nvarchar(max) NULL,
        [list_date] nvarchar(max) NULL,
        [delist_date] nvarchar(max) NULL,
        [exchange] nvarchar(max) NULL,
        [PayloadJson] nvarchar(max) NOT NULL DEFAULT N'{}',
        [SyncedAtUtc] nvarchar(max) NOT NULL,
        CONSTRAINT [PK_us_basic] PRIMARY KEY ([RowKey])
    );
END;

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[us_basic]', N'U') AND [name] = N'IX_us_basic_StockCode')
CREATE INDEX [IX_us_basic_StockCode] ON [dbo].[us_basic] ([StockCode]);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[us_basic]', N'U') AND [name] = N'IX_us_basic_DataDate')
CREATE INDEX [IX_us_basic_DataDate] ON [dbo].[us_basic] ([DataDate]);
