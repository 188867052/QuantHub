IF OBJECT_ID(N'[dbo].[fund_aum_amc_kofia]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[fund_aum_amc_kofia] (
        [RowKey] nvarchar(450) NOT NULL,
        [StockCode] nvarchar(450) NULL,
        [DataDate] nvarchar(450) NULL,
        [value_type] nvarchar(max) NULL,
        [investment_region] nvarchar(max) NULL,
        [cis_type] nvarchar(max) NULL,
        [public_private] nvarchar(max) NULL,
        [company_name] nvarchar(max) NULL,
        [securities_equity] float NULL,
        [securities_hybrid_equity] float NULL,
        [securities_hybrid_bond] float NULL,
        [securities_bond] float NULL,
        [securities_fund_of_funds] float NULL,
        [short_term_finance] float NULL,
        [derivatives] float NULL,
        [real_estate] float NULL,
        [special_asset] float NULL,
        [hybrid_asset] float NULL,
        [pef] float NULL,
        [other_discretionary] float NULL,
        [total] float NULL,
        [under_fiduciary_mgmt] float NULL,
        [change_prev_day] float NULL,
        [change_prev_year] float NULL,
        [PayloadJson] nvarchar(max) NOT NULL DEFAULT N'{}',
        [SyncedAtUtc] nvarchar(max) NOT NULL,
        CONSTRAINT [PK_fund_aum_amc_kofia] PRIMARY KEY ([RowKey])
    );
END;

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[fund_aum_amc_kofia]', N'U') AND [name] = N'IX_fund_aum_amc_kofia_StockCode')
CREATE INDEX [IX_fund_aum_amc_kofia_StockCode] ON [dbo].[fund_aum_amc_kofia] ([StockCode]);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[fund_aum_amc_kofia]', N'U') AND [name] = N'IX_fund_aum_amc_kofia_DataDate')
CREATE INDEX [IX_fund_aum_amc_kofia_DataDate] ON [dbo].[fund_aum_amc_kofia] ([DataDate]);
