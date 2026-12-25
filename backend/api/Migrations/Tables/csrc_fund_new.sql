IF OBJECT_ID(N'[dbo].[csrc_fund_new]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[csrc_fund_new] (
        [RowKey] nvarchar(450) NOT NULL,
        [StockCode] nvarchar(450) NULL,
        [DataDate] nvarchar(450) NULL,
        [title] nvarchar(max) NULL,
        [company] nvarchar(max) NULL,
        [fund_name] nvarchar(max) NULL,
        [type] nvarchar(max) NULL,
        [report_date] nvarchar(max) NULL,
        [status] nvarchar(max) NULL,
        [status_date] nvarchar(max) NULL,
        [report_category] nvarchar(max) NULL,
        [has_license] nvarchar(max) NULL,
        [PayloadJson] nvarchar(max) NOT NULL DEFAULT N'{}',
        [SyncedAtUtc] nvarchar(max) NOT NULL,
        CONSTRAINT [PK_csrc_fund_new] PRIMARY KEY ([RowKey])
    );
END;

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[csrc_fund_new]', N'U') AND [name] = N'IX_csrc_fund_new_StockCode')
CREATE INDEX [IX_csrc_fund_new_StockCode] ON [dbo].[csrc_fund_new] ([StockCode]);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[csrc_fund_new]', N'U') AND [name] = N'IX_csrc_fund_new_DataDate')
CREATE INDEX [IX_csrc_fund_new_DataDate] ON [dbo].[csrc_fund_new] ([DataDate]);
