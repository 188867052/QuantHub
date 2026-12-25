IF OBJECT_ID(N'[dbo].[etf_basic]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[etf_basic] (
        [RowKey] nvarchar(450) NOT NULL,
        [StockCode] nvarchar(450) NULL,
        [DataDate] nvarchar(450) NULL,
        [csname] nvarchar(max) NULL,
        [extname] nvarchar(max) NULL,
        [cname] nvarchar(max) NULL,
        [index_code] nvarchar(max) NULL,
        [index_name] nvarchar(max) NULL,
        [setup_date] nvarchar(max) NULL,
        [list_date] nvarchar(max) NULL,
        [list_status] nvarchar(max) NULL,
        [exchange] nvarchar(max) NULL,
        [mgr_name] nvarchar(max) NULL,
        [custod_name] nvarchar(max) NULL,
        [mgt_fee] float NULL,
        [etf_type] nvarchar(max) NULL,
        [etflof] nvarchar(max) NULL,
        [PayloadJson] nvarchar(max) NOT NULL DEFAULT N'{}',
        [SyncedAtUtc] nvarchar(max) NOT NULL,
        CONSTRAINT [PK_etf_basic] PRIMARY KEY ([RowKey])
    );
END;

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[etf_basic]', N'U') AND [name] = N'IX_etf_basic_StockCode')
CREATE INDEX [IX_etf_basic_StockCode] ON [dbo].[etf_basic] ([StockCode]);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[etf_basic]', N'U') AND [name] = N'IX_etf_basic_DataDate')
CREATE INDEX [IX_etf_basic_DataDate] ON [dbo].[etf_basic] ([DataDate]);
