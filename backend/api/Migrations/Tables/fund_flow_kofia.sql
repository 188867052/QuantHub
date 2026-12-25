IF OBJECT_ID(N'[dbo].[fund_flow_kofia]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[fund_flow_kofia] (
        [RowKey] nvarchar(450) NOT NULL,
        [StockCode] nvarchar(450) NULL,
        [DataDate] nvarchar(450) NULL,
        [cis_type] nvarchar(max) NULL,
        [public_private] nvarchar(max) NULL,
        [fund_category] nvarchar(max) NULL,
        [etf_included] nvarchar(max) NULL,
        [total_establishment] float NULL,
        [total_termination] float NULL,
        [total_change] float NULL,
        [domestic_establishment] float NULL,
        [domestic_termination] float NULL,
        [domestic_change] float NULL,
        [overseas_establishment] float NULL,
        [overseas_termination] float NULL,
        [overseas_change] float NULL,
        [PayloadJson] nvarchar(max) NOT NULL DEFAULT N'{}',
        [SyncedAtUtc] nvarchar(max) NOT NULL,
        CONSTRAINT [PK_fund_flow_kofia] PRIMARY KEY ([RowKey])
    );
END;

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[fund_flow_kofia]', N'U') AND [name] = N'IX_fund_flow_kofia_StockCode')
CREATE INDEX [IX_fund_flow_kofia_StockCode] ON [dbo].[fund_flow_kofia] ([StockCode]);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[fund_flow_kofia]', N'U') AND [name] = N'IX_fund_flow_kofia_DataDate')
CREATE INDEX [IX_fund_flow_kofia_DataDate] ON [dbo].[fund_flow_kofia] ([DataDate]);
