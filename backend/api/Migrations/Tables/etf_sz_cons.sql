IF OBJECT_ID(N'[dbo].[etf_sz_cons]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[etf_sz_cons] (
        [RowKey] nvarchar(450) NOT NULL,
        [StockCode] nvarchar(450) NULL,
        [DataDate] nvarchar(450) NULL,
        [con_code] nvarchar(max) NULL,
        [con_name] nvarchar(max) NULL,
        [qty] bigint NULL,
        [sub_flag] nvarchar(max) NULL,
        [cpr] float NULL,
        [rdr] float NULL,
        [sub_cc] float NULL,
        [red_cc] float NULL,
        [exchange] nvarchar(max) NULL,
        [PayloadJson] nvarchar(max) NOT NULL DEFAULT N'{}',
        [SyncedAtUtc] nvarchar(max) NOT NULL,
        CONSTRAINT [PK_etf_sz_cons] PRIMARY KEY ([RowKey])
    );
END;

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[etf_sz_cons]', N'U') AND [name] = N'IX_etf_sz_cons_StockCode')
CREATE INDEX [IX_etf_sz_cons_StockCode] ON [dbo].[etf_sz_cons] ([StockCode]);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[etf_sz_cons]', N'U') AND [name] = N'IX_etf_sz_cons_DataDate')
CREATE INDEX [IX_etf_sz_cons_DataDate] ON [dbo].[etf_sz_cons] ([DataDate]);
