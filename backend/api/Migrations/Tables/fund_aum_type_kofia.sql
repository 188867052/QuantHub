IF OBJECT_ID(N'[dbo].[fund_aum_type_kofia]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[fund_aum_type_kofia] (
        [RowKey] nvarchar(450) NOT NULL,
        [StockCode] nvarchar(450) NULL,
        [DataDate] nvarchar(450) NULL,
        [equity] float NULL,
        [hybrid_equity] float NULL,
        [hybrid_bond] float NULL,
        [bond] float NULL,
        [fund_of_funds] float NULL,
        [short_term_finance] float NULL,
        [derivatives] float NULL,
        [real_estate] float NULL,
        [special_asset] float NULL,
        [hybrid_asset] float NULL,
        [total] float NULL,
        [PayloadJson] nvarchar(max) NOT NULL DEFAULT N'{}',
        [SyncedAtUtc] nvarchar(max) NOT NULL,
        CONSTRAINT [PK_fund_aum_type_kofia] PRIMARY KEY ([RowKey])
    );
END;

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[fund_aum_type_kofia]', N'U') AND [name] = N'IX_fund_aum_type_kofia_StockCode')
CREATE INDEX [IX_fund_aum_type_kofia_StockCode] ON [dbo].[fund_aum_type_kofia] ([StockCode]);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[fund_aum_type_kofia]', N'U') AND [name] = N'IX_fund_aum_type_kofia_DataDate')
CREATE INDEX [IX_fund_aum_type_kofia_DataDate] ON [dbo].[fund_aum_type_kofia] ([DataDate]);
