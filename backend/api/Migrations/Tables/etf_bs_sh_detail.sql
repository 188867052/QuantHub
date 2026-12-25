IF OBJECT_ID(N'[dbo].[etf_bs_sh_detail]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[etf_bs_sh_detail] (
        [RowKey] nvarchar(450) NOT NULL,
        [StockCode] nvarchar(450) NULL,
        [DataDate] nvarchar(450) NULL,
        [ann_date] nvarchar(max) NULL,
        [etf_name] nvarchar(max) NULL,
        [comp_name] nvarchar(max) NULL,
        [pre_cash_component] nvarchar(max) NULL,
        [navpercu] nvarchar(max) NULL,
        [nav] float NULL,
        [estimated_cash_component] float NULL,
        [max_cash_ratio] float NULL,
        [creation_limit] nvarchar(max) NULL,
        [redemption_limit] nvarchar(max) NULL,
        [publish_iopv] nvarchar(max) NULL,
        [creation_redemption_unit] bigint NULL,
        [creation_redemption] nvarchar(max) NULL,
        [etf_class] nvarchar(max) NULL,
        [PayloadJson] nvarchar(max) NOT NULL DEFAULT N'{}',
        [SyncedAtUtc] nvarchar(max) NOT NULL,
        CONSTRAINT [PK_etf_bs_sh_detail] PRIMARY KEY ([RowKey])
    );
END;

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[etf_bs_sh_detail]', N'U') AND [name] = N'IX_etf_bs_sh_detail_StockCode')
CREATE INDEX [IX_etf_bs_sh_detail_StockCode] ON [dbo].[etf_bs_sh_detail] ([StockCode]);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[etf_bs_sh_detail]', N'U') AND [name] = N'IX_etf_bs_sh_detail_DataDate')
CREATE INDEX [IX_etf_bs_sh_detail_DataDate] ON [dbo].[etf_bs_sh_detail] ([DataDate]);
