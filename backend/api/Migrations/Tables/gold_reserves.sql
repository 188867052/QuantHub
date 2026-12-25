IF OBJECT_ID(N'[dbo].[gold_reserves]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[gold_reserves] (
        [RowKey] nvarchar(450) NOT NULL,
        [StockCode] nvarchar(450) NULL,
        [DataDate] nvarchar(450) NULL,
        [month] nvarchar(max) NULL,
        [ann_date] nvarchar(max) NULL,
        [gold_usd] float NULL,
        [gold_sdr] float NULL,
        [usd_sdr] float NULL,
        [gold_oz] float NULL,
        [PayloadJson] nvarchar(max) NOT NULL DEFAULT N'{}',
        [SyncedAtUtc] nvarchar(max) NOT NULL,
        CONSTRAINT [PK_gold_reserves] PRIMARY KEY ([RowKey])
    );
END;

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[gold_reserves]', N'U') AND [name] = N'IX_gold_reserves_StockCode')
CREATE INDEX [IX_gold_reserves_StockCode] ON [dbo].[gold_reserves] ([StockCode]);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[gold_reserves]', N'U') AND [name] = N'IX_gold_reserves_DataDate')
CREATE INDEX [IX_gold_reserves_DataDate] ON [dbo].[gold_reserves] ([DataDate]);
