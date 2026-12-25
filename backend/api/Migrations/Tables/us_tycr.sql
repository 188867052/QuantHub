IF OBJECT_ID(N'[dbo].[us_tycr]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[us_tycr] (
        [RowKey] nvarchar(450) NOT NULL,
        [StockCode] nvarchar(450) NULL,
        [DataDate] nvarchar(450) NULL,
        [m1] float NULL,
        [m2] float NULL,
        [m3] float NULL,
        [m4] float NULL,
        [m6] float NULL,
        [y1] float NULL,
        [y2] float NULL,
        [y3] float NULL,
        [y5] float NULL,
        [y7] float NULL,
        [y10] float NULL,
        [y20] float NULL,
        [y30] float NULL,
        [PayloadJson] nvarchar(max) NOT NULL DEFAULT N'{}',
        [SyncedAtUtc] nvarchar(max) NOT NULL,
        CONSTRAINT [PK_us_tycr] PRIMARY KEY ([RowKey])
    );
END;

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[us_tycr]', N'U') AND [name] = N'IX_us_tycr_StockCode')
CREATE INDEX [IX_us_tycr_StockCode] ON [dbo].[us_tycr] ([StockCode]);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[us_tycr]', N'U') AND [name] = N'IX_us_tycr_DataDate')
CREATE INDEX [IX_us_tycr_DataDate] ON [dbo].[us_tycr] ([DataDate]);
