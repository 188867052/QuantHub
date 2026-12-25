IF OBJECT_ID(N'[dbo].[us_bp]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[us_bp] (
        [RowKey] nvarchar(450) NOT NULL,
        [StockCode] nvarchar(450) NULL,
        [DataDate] nvarchar(450) NULL,
        [category] nvarchar(max) NULL,
        [unit] nvarchar(max) NULL,
        [value] float NULL,
        [PayloadJson] nvarchar(max) NOT NULL DEFAULT N'{}',
        [SyncedAtUtc] nvarchar(max) NOT NULL,
        CONSTRAINT [PK_us_bp] PRIMARY KEY ([RowKey])
    );
END;

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[us_bp]', N'U') AND [name] = N'IX_us_bp_StockCode')
CREATE INDEX [IX_us_bp_StockCode] ON [dbo].[us_bp] ([StockCode]);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[us_bp]', N'U') AND [name] = N'IX_us_bp_DataDate')
CREATE INDEX [IX_us_bp_DataDate] ON [dbo].[us_bp] ([DataDate]);
