IF OBJECT_ID(N'[dbo].[us_tbr]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[us_tbr] (
        [RowKey] nvarchar(450) NOT NULL,
        [StockCode] nvarchar(450) NULL,
        [DataDate] nvarchar(450) NULL,
        [w4_bd] float NULL,
        [w4_ce] float NULL,
        [w8_bd] float NULL,
        [w8_ce] float NULL,
        [w13_bd] float NULL,
        [w13_ce] float NULL,
        [w17_bd] float NULL,
        [w17_ce] float NULL,
        [w26_bd] float NULL,
        [w26_ce] float NULL,
        [w52_bd] float NULL,
        [w52_ce] float NULL,
        [PayloadJson] nvarchar(max) NOT NULL DEFAULT N'{}',
        [SyncedAtUtc] nvarchar(max) NOT NULL,
        CONSTRAINT [PK_us_tbr] PRIMARY KEY ([RowKey])
    );
END;

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[us_tbr]', N'U') AND [name] = N'IX_us_tbr_StockCode')
CREATE INDEX [IX_us_tbr_StockCode] ON [dbo].[us_tbr] ([StockCode]);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[us_tbr]', N'U') AND [name] = N'IX_us_tbr_DataDate')
CREATE INDEX [IX_us_tbr_DataDate] ON [dbo].[us_tbr] ([DataDate]);
