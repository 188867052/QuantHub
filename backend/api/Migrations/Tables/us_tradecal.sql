IF OBJECT_ID(N'[dbo].[us_tradecal]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[us_tradecal] (
        [RowKey] nvarchar(450) NOT NULL,
        [StockCode] nvarchar(450) NULL,
        [DataDate] nvarchar(450) NULL,
        [cal_date] nvarchar(max) NULL,
        [is_open] bigint NULL,
        [pretrade_date] nvarchar(max) NULL,
        [PayloadJson] nvarchar(max) NOT NULL DEFAULT N'{}',
        [SyncedAtUtc] nvarchar(max) NOT NULL,
        CONSTRAINT [PK_us_tradecal] PRIMARY KEY ([RowKey])
    );
END;

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[us_tradecal]', N'U') AND [name] = N'IX_us_tradecal_StockCode')
CREATE INDEX [IX_us_tradecal_StockCode] ON [dbo].[us_tradecal] ([StockCode]);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[us_tradecal]', N'U') AND [name] = N'IX_us_tradecal_DataDate')
CREATE INDEX [IX_us_tradecal_DataDate] ON [dbo].[us_tradecal] ([DataDate]);
