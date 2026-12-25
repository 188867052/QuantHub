IF OBJECT_ID(N'[dbo].[sdr_reserves]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[sdr_reserves] (
        [RowKey] nvarchar(450) NOT NULL,
        [StockCode] nvarchar(450) NULL,
        [DataDate] nvarchar(450) NULL,
        [month] nvarchar(max) NULL,
        [ann_date] nvarchar(max) NULL,
        [sdr_usd] float NULL,
        [sdr_sdr] float NULL,
        [usd_sdr] float NULL,
        [PayloadJson] nvarchar(max) NOT NULL DEFAULT N'{}',
        [SyncedAtUtc] nvarchar(max) NOT NULL,
        CONSTRAINT [PK_sdr_reserves] PRIMARY KEY ([RowKey])
    );
END;

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[sdr_reserves]', N'U') AND [name] = N'IX_sdr_reserves_StockCode')
CREATE INDEX [IX_sdr_reserves_StockCode] ON [dbo].[sdr_reserves] ([StockCode]);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[sdr_reserves]', N'U') AND [name] = N'IX_sdr_reserves_DataDate')
CREATE INDEX [IX_sdr_reserves_DataDate] ON [dbo].[sdr_reserves] ([DataDate]);
