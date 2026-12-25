IF OBJECT_ID(N'[dbo].[us_rs]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[us_rs] (
        [RowKey] nvarchar(450) NOT NULL,
        [StockCode] nvarchar(450) NULL,
        [DataDate] nvarchar(450) NULL,
        [category] nvarchar(max) NULL,
        [unit] nvarchar(max) NULL,
        [value] float NULL,
        [PayloadJson] nvarchar(max) NOT NULL DEFAULT N'{}',
        [SyncedAtUtc] nvarchar(max) NOT NULL,
        CONSTRAINT [PK_us_rs] PRIMARY KEY ([RowKey])
    );
END;

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[us_rs]', N'U') AND [name] = N'IX_us_rs_StockCode')
CREATE INDEX [IX_us_rs_StockCode] ON [dbo].[us_rs] ([StockCode]);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[us_rs]', N'U') AND [name] = N'IX_us_rs_DataDate')
CREATE INDEX [IX_us_rs_DataDate] ON [dbo].[us_rs] ([DataDate]);
