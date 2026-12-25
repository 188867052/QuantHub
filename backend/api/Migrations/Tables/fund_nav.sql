IF OBJECT_ID(N'[dbo].[fund_nav]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[fund_nav] (
        [RowKey] nvarchar(450) NOT NULL,
        [StockCode] nvarchar(450) NULL,
        [DataDate] nvarchar(450) NULL,
        [ann_date] nvarchar(max) NULL,
        [nav_date] nvarchar(max) NULL,
        [unit_nav] float NULL,
        [accum_nav] float NULL,
        [accum_div] float NULL,
        [net_asset] float NULL,
        [total_netasset] float NULL,
        [adj_nav] float NULL,
        [PayloadJson] nvarchar(max) NOT NULL DEFAULT N'{}',
        [SyncedAtUtc] nvarchar(max) NOT NULL,
        CONSTRAINT [PK_fund_nav] PRIMARY KEY ([RowKey])
    );
END;

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[fund_nav]', N'U') AND [name] = N'IX_fund_nav_StockCode')
CREATE INDEX [IX_fund_nav_StockCode] ON [dbo].[fund_nav] ([StockCode]);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[fund_nav]', N'U') AND [name] = N'IX_fund_nav_DataDate')
CREATE INDEX [IX_fund_nav_DataDate] ON [dbo].[fund_nav] ([DataDate]);
