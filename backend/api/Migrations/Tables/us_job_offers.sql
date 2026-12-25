IF OBJECT_ID(N'[dbo].[us_job_offers]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[us_job_offers] (
        [RowKey] nvarchar(450) NOT NULL,
        [StockCode] nvarchar(450) NULL,
        [DataDate] nvarchar(450) NULL,
        [ts_date] nvarchar(max) NULL,
        [category] nvarchar(max) NULL,
        [unit] nvarchar(max) NULL,
        [value] float NULL,
        [PayloadJson] nvarchar(max) NOT NULL DEFAULT N'{}',
        [SyncedAtUtc] nvarchar(max) NOT NULL,
        CONSTRAINT [PK_us_job_offers] PRIMARY KEY ([RowKey])
    );
END;

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[us_job_offers]', N'U') AND [name] = N'IX_us_job_offers_StockCode')
CREATE INDEX [IX_us_job_offers_StockCode] ON [dbo].[us_job_offers] ([StockCode]);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[us_job_offers]', N'U') AND [name] = N'IX_us_job_offers_DataDate')
CREATE INDEX [IX_us_job_offers_DataDate] ON [dbo].[us_job_offers] ([DataDate]);
