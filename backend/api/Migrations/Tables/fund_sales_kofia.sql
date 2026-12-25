IF OBJECT_ID(N'[dbo].[fund_sales_kofia]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[fund_sales_kofia] (
        [RowKey] nvarchar(450) NOT NULL,
        [StockCode] nvarchar(450) NULL,
        [DataDate] nvarchar(450) NULL,
        [value_type] nvarchar(max) NULL,
        [investment_region] nvarchar(max) NULL,
        [cis_type] nvarchar(max) NULL,
        [public_private] nvarchar(max) NULL,
        [fund_type] nvarchar(max) NULL,
        [securities_data] float NULL,
        [securities_ratio] float NULL,
        [bank_data] float NULL,
        [bank_ratio] float NULL,
        [insurance_data] float NULL,
        [insurance_ratio] float NULL,
        [others_data] float NULL,
        [others_ratio] float NULL,
        [total] float NULL,
        [PayloadJson] nvarchar(max) NOT NULL DEFAULT N'{}',
        [SyncedAtUtc] nvarchar(max) NOT NULL,
        CONSTRAINT [PK_fund_sales_kofia] PRIMARY KEY ([RowKey])
    );
END;

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[fund_sales_kofia]', N'U') AND [name] = N'IX_fund_sales_kofia_StockCode')
CREATE INDEX [IX_fund_sales_kofia_StockCode] ON [dbo].[fund_sales_kofia] ([StockCode]);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[fund_sales_kofia]', N'U') AND [name] = N'IX_fund_sales_kofia_DataDate')
CREATE INDEX [IX_fund_sales_kofia_DataDate] ON [dbo].[fund_sales_kofia] ([DataDate]);
