IF OBJECT_ID(N'[dbo].[fund_basic]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[fund_basic] (
        [RowKey] nvarchar(450) NOT NULL,
        [StockCode] nvarchar(450) NULL,
        [DataDate] nvarchar(450) NULL,
        [name] nvarchar(max) NULL,
        [management] nvarchar(max) NULL,
        [custodian] nvarchar(max) NULL,
        [fund_type] nvarchar(max) NULL,
        [found_date] nvarchar(max) NULL,
        [due_date] nvarchar(max) NULL,
        [list_date] nvarchar(max) NULL,
        [issue_date] nvarchar(max) NULL,
        [delist_date] nvarchar(max) NULL,
        [issue_amount] float NULL,
        [m_fee] float NULL,
        [c_fee] float NULL,
        [duration_year] float NULL,
        [p_value] float NULL,
        [min_amount] float NULL,
        [exp_return] float NULL,
        [benchmark] nvarchar(max) NULL,
        [status] nvarchar(max) NULL,
        [invest_type] nvarchar(max) NULL,
        [type] nvarchar(max) NULL,
        [trustee] nvarchar(max) NULL,
        [purc_startdate] nvarchar(max) NULL,
        [redm_startdate] nvarchar(max) NULL,
        [market] nvarchar(max) NULL,
        [PayloadJson] nvarchar(max) NOT NULL DEFAULT N'{}',
        [SyncedAtUtc] nvarchar(max) NOT NULL,
        CONSTRAINT [PK_fund_basic] PRIMARY KEY ([RowKey])
    );
END;

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[fund_basic]', N'U') AND [name] = N'IX_fund_basic_StockCode')
CREATE INDEX [IX_fund_basic_StockCode] ON [dbo].[fund_basic] ([StockCode]);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[fund_basic]', N'U') AND [name] = N'IX_fund_basic_DataDate')
CREATE INDEX [IX_fund_basic_DataDate] ON [dbo].[fund_basic] ([DataDate]);
