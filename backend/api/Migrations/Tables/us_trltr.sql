IF OBJECT_ID(N'[dbo].[us_trltr]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[us_trltr] (
        [RowKey] nvarchar(450) NOT NULL,
        [StockCode] nvarchar(450) NULL,
        [DataDate] nvarchar(450) NULL,
        [ltr_avg] float NULL,
        [PayloadJson] nvarchar(max) NOT NULL DEFAULT N'{}',
        [SyncedAtUtc] nvarchar(max) NOT NULL,
        CONSTRAINT [PK_us_trltr] PRIMARY KEY ([RowKey])
    );
END;

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[us_trltr]', N'U') AND [name] = N'IX_us_trltr_StockCode')
CREATE INDEX [IX_us_trltr_StockCode] ON [dbo].[us_trltr] ([StockCode]);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[us_trltr]', N'U') AND [name] = N'IX_us_trltr_DataDate')
CREATE INDEX [IX_us_trltr_DataDate] ON [dbo].[us_trltr] ([DataDate]);
