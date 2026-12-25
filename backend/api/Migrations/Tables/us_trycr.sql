IF OBJECT_ID(N'[dbo].[us_trycr]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[us_trycr] (
        [RowKey] nvarchar(450) NOT NULL,
        [StockCode] nvarchar(450) NULL,
        [DataDate] nvarchar(450) NULL,
        [y5] float NULL,
        [y7] float NULL,
        [y10] float NULL,
        [y20] float NULL,
        [y30] float NULL,
        [PayloadJson] nvarchar(max) NOT NULL DEFAULT N'{}',
        [SyncedAtUtc] nvarchar(max) NOT NULL,
        CONSTRAINT [PK_us_trycr] PRIMARY KEY ([RowKey])
    );
END;

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[us_trycr]', N'U') AND [name] = N'IX_us_trycr_StockCode')
CREATE INDEX [IX_us_trycr_StockCode] ON [dbo].[us_trycr] ([StockCode]);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[us_trycr]', N'U') AND [name] = N'IX_us_trycr_DataDate')
CREATE INDEX [IX_us_trycr_DataDate] ON [dbo].[us_trycr] ([DataDate]);
