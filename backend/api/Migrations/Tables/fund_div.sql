IF OBJECT_ID(N'[dbo].[fund_div]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[fund_div] (
        [RowKey] nvarchar(450) NOT NULL,
        [StockCode] nvarchar(450) NULL,
        [DataDate] nvarchar(450) NULL,
        [ann_date] nvarchar(max) NULL,
        [imp_anndate] nvarchar(max) NULL,
        [base_date] nvarchar(max) NULL,
        [div_proc] nvarchar(max) NULL,
        [record_date] nvarchar(max) NULL,
        [ex_date] nvarchar(max) NULL,
        [pay_date] nvarchar(max) NULL,
        [earpay_date] nvarchar(max) NULL,
        [net_ex_date] nvarchar(max) NULL,
        [div_cash] float NULL,
        [base_unit] float NULL,
        [ear_distr] float NULL,
        [ear_amount] float NULL,
        [account_date] nvarchar(max) NULL,
        [base_year] nvarchar(max) NULL,
        [PayloadJson] nvarchar(max) NOT NULL DEFAULT N'{}',
        [SyncedAtUtc] nvarchar(max) NOT NULL,
        CONSTRAINT [PK_fund_div] PRIMARY KEY ([RowKey])
    );
END;

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[fund_div]', N'U') AND [name] = N'IX_fund_div_StockCode')
CREATE INDEX [IX_fund_div_StockCode] ON [dbo].[fund_div] ([StockCode]);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[fund_div]', N'U') AND [name] = N'IX_fund_div_DataDate')
CREATE INDEX [IX_fund_div_DataDate] ON [dbo].[fund_div] ([DataDate]);
