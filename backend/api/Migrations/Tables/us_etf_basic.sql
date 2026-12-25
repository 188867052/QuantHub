IF OBJECT_ID(N'[dbo].[us_etf_basic]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[us_etf_basic] (
        [RowKey] nvarchar(450) NOT NULL,
        [StockCode] nvarchar(450) NULL,
        [DataDate] nvarchar(450) NULL,
        [name] nvarchar(max) NULL,
        [enname] nvarchar(max) NULL,
        [exchange] nvarchar(max) NULL,
        [list_date] nvarchar(max) NULL,
        [delist_date] nvarchar(max) NULL,
        [list_status] nvarchar(max) NULL,
        [type] nvarchar(max) NULL,
        [setup_country] nvarchar(max) NULL,
        [mgr_name] nvarchar(max) NULL,
        [custod_name] nvarchar(max) NULL,
        [invest_goal] nvarchar(max) NULL,
        [fund_class_oper] nvarchar(max) NULL,
        [fund_type] nvarchar(max) NULL,
        [invest_field] nvarchar(max) NULL,
        [invest_strat] nvarchar(max) NULL,
        [divi_type] nvarchar(max) NULL,
        [divi_freq] nvarchar(max) NULL,
        [index_code] nvarchar(max) NULL,
        [index_name] nvarchar(max) NULL,
        [curr_type] nvarchar(max) NULL,
        [is_lever] nvarchar(max) NULL,
        [lever_mult] nvarchar(max) NULL,
        [lever_adjust_freq] nvarchar(max) NULL,
        [min_pur_redem_unit] nvarchar(max) NULL,
        [min_pur_redem_cost] nvarchar(max) NULL,
        [fund_desc] nvarchar(max) NULL,
        [PayloadJson] nvarchar(max) NOT NULL DEFAULT N'{}',
        [SyncedAtUtc] nvarchar(max) NOT NULL,
        CONSTRAINT [PK_us_etf_basic] PRIMARY KEY ([RowKey])
    );
END;

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[us_etf_basic]', N'U') AND [name] = N'IX_us_etf_basic_StockCode')
CREATE INDEX [IX_us_etf_basic_StockCode] ON [dbo].[us_etf_basic] ([StockCode]);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[us_etf_basic]', N'U') AND [name] = N'IX_us_etf_basic_DataDate')
CREATE INDEX [IX_us_etf_basic_DataDate] ON [dbo].[us_etf_basic] ([DataDate]);
