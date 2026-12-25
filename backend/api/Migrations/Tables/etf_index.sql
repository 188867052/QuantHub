IF OBJECT_ID(N'[dbo].[etf_index]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[etf_index] (
        [RowKey] nvarchar(450) NOT NULL,
        [StockCode] nvarchar(450) NULL,
        [DataDate] nvarchar(450) NULL,
        [indx_name] nvarchar(max) NULL,
        [indx_csname] nvarchar(max) NULL,
        [pub_party_name] nvarchar(max) NULL,
        [pub_date] nvarchar(max) NULL,
        [base_date] nvarchar(max) NULL,
        [bp] float NULL,
        [adj_circle] nvarchar(max) NULL,
        [PayloadJson] nvarchar(max) NOT NULL DEFAULT N'{}',
        [SyncedAtUtc] nvarchar(max) NOT NULL,
        CONSTRAINT [PK_etf_index] PRIMARY KEY ([RowKey])
    );
END;

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[etf_index]', N'U') AND [name] = N'IX_etf_index_StockCode')
CREATE INDEX [IX_etf_index_StockCode] ON [dbo].[etf_index] ([StockCode]);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[etf_index]', N'U') AND [name] = N'IX_etf_index_DataDate')
CREATE INDEX [IX_etf_index_DataDate] ON [dbo].[etf_index] ([DataDate]);
