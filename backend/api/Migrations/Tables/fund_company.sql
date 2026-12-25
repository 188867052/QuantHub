IF OBJECT_ID(N'[dbo].[fund_company]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[fund_company] (
        [RowKey] nvarchar(450) NOT NULL,
        [StockCode] nvarchar(450) NULL,
        [DataDate] nvarchar(450) NULL,
        [name] nvarchar(max) NULL,
        [shortname] nvarchar(max) NULL,
        [short_enname] nvarchar(max) NULL,
        [province] nvarchar(max) NULL,
        [city] nvarchar(max) NULL,
        [address] nvarchar(max) NULL,
        [phone] nvarchar(max) NULL,
        [office] nvarchar(max) NULL,
        [website] nvarchar(max) NULL,
        [chairman] nvarchar(max) NULL,
        [manager] nvarchar(max) NULL,
        [reg_capital] float NULL,
        [setup_date] nvarchar(max) NULL,
        [end_date] nvarchar(max) NULL,
        [employees] float NULL,
        [main_business] nvarchar(max) NULL,
        [org_code] nvarchar(max) NULL,
        [credit_code] nvarchar(max) NULL,
        [PayloadJson] nvarchar(max) NOT NULL DEFAULT N'{}',
        [SyncedAtUtc] nvarchar(max) NOT NULL,
        CONSTRAINT [PK_fund_company] PRIMARY KEY ([RowKey])
    );
END;

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[fund_company]', N'U') AND [name] = N'IX_fund_company_StockCode')
CREATE INDEX [IX_fund_company_StockCode] ON [dbo].[fund_company] ([StockCode]);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[fund_company]', N'U') AND [name] = N'IX_fund_company_DataDate')
CREATE INDEX [IX_fund_company_DataDate] ON [dbo].[fund_company] ([DataDate]);
