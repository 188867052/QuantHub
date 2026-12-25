IF OBJECT_ID(N'[dbo].[fund_overseas_kofia]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[fund_overseas_kofia] (
        [RowKey] nvarchar(450) NOT NULL,
        [StockCode] nvarchar(450) NULL,
        [DataDate] nvarchar(450) NULL,
        [cis_type] nvarchar(max) NULL,
        [public_private] nvarchar(max) NULL,
        [fund_type] nvarchar(max) NULL,
        [overseas_fund_count] float NULL,
        [overseas_aum] float NULL,
        [overseas_nav] float NULL,
        [mixed_fund_count] float NULL,
        [mixed_aum] float NULL,
        [mixed_nav] float NULL,
        [PayloadJson] nvarchar(max) NOT NULL DEFAULT N'{}',
        [SyncedAtUtc] nvarchar(max) NOT NULL,
        CONSTRAINT [PK_fund_overseas_kofia] PRIMARY KEY ([RowKey])
    );
END;

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[fund_overseas_kofia]', N'U') AND [name] = N'IX_fund_overseas_kofia_StockCode')
CREATE INDEX [IX_fund_overseas_kofia_StockCode] ON [dbo].[fund_overseas_kofia] ([StockCode]);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[fund_overseas_kofia]', N'U') AND [name] = N'IX_fund_overseas_kofia_DataDate')
CREATE INDEX [IX_fund_overseas_kofia_DataDate] ON [dbo].[fund_overseas_kofia] ([DataDate]);
