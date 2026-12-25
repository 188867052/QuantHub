IF OBJECT_ID(N'[dbo].[us_tltr]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[us_tltr] (
        [RowKey] nvarchar(450) NOT NULL,
        [StockCode] nvarchar(450) NULL,
        [DataDate] nvarchar(450) NULL,
        [ltc] float NULL,
        [cmt] float NULL,
        [e_factor] float NULL,
        [PayloadJson] nvarchar(max) NOT NULL DEFAULT N'{}',
        [SyncedAtUtc] nvarchar(max) NOT NULL,
        CONSTRAINT [PK_us_tltr] PRIMARY KEY ([RowKey])
    );
END;

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[us_tltr]', N'U') AND [name] = N'IX_us_tltr_StockCode')
CREATE INDEX [IX_us_tltr_StockCode] ON [dbo].[us_tltr] ([StockCode]);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[us_tltr]', N'U') AND [name] = N'IX_us_tltr_DataDate')
CREATE INDEX [IX_us_tltr_DataDate] ON [dbo].[us_tltr] ([DataDate]);
