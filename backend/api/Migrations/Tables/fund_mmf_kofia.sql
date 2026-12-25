IF OBJECT_ID(N'[dbo].[fund_mmf_kofia]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[fund_mmf_kofia] (
        [RowKey] nvarchar(450) NOT NULL,
        [StockCode] nvarchar(450) NULL,
        [DataDate] nvarchar(450) NULL,
        [value_type] nvarchar(max) NULL,
        [asset_management_firm] nvarchar(max) NULL,
        [mmf_total] float NULL,
        [mmf_individual] float NULL,
        [mmf_corporate] float NULL,
        [mmf_under_former_law] float NULL,
        [change_prev_day] float NULL,
        [change_prev_month] float NULL,
        [PayloadJson] nvarchar(max) NOT NULL DEFAULT N'{}',
        [SyncedAtUtc] nvarchar(max) NOT NULL,
        CONSTRAINT [PK_fund_mmf_kofia] PRIMARY KEY ([RowKey])
    );
END;

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[fund_mmf_kofia]', N'U') AND [name] = N'IX_fund_mmf_kofia_StockCode')
CREATE INDEX [IX_fund_mmf_kofia_StockCode] ON [dbo].[fund_mmf_kofia] ([StockCode]);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[fund_mmf_kofia]', N'U') AND [name] = N'IX_fund_mmf_kofia_DataDate')
CREATE INDEX [IX_fund_mmf_kofia_DataDate] ON [dbo].[fund_mmf_kofia] ([DataDate]);
