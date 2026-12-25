IF OBJECT_ID(N'[dbo].[etf_share_size]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[etf_share_size] (
        [RowKey] nvarchar(450) NOT NULL,
        [StockCode] nvarchar(450) NULL,
        [DataDate] nvarchar(450) NULL,
        [etf_name] nvarchar(max) NULL,
        [total_share] float NULL,
        [total_size] float NULL,
        [nav] float NULL,
        [close] float NULL,
        [exchange] nvarchar(max) NULL,
        [PayloadJson] nvarchar(max) NOT NULL DEFAULT N'{}',
        [SyncedAtUtc] nvarchar(max) NOT NULL,
        CONSTRAINT [PK_etf_share_size] PRIMARY KEY ([RowKey])
    );
END;

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[etf_share_size]', N'U') AND [name] = N'IX_etf_share_size_StockCode')
CREATE INDEX [IX_etf_share_size_StockCode] ON [dbo].[etf_share_size] ([StockCode]);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[etf_share_size]', N'U') AND [name] = N'IX_etf_share_size_DataDate')
CREATE INDEX [IX_etf_share_size_DataDate] ON [dbo].[etf_share_size] ([DataDate]);
