IF OBJECT_ID(N'[dbo].[opt_vol_org]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[opt_vol_org] (
        [RowKey] nvarchar(450) NOT NULL,
        [StockCode] nvarchar(450) NULL,
        [DataDate] nvarchar(450) NULL,
        [underlying_name] nvarchar(max) NULL,
        [exchange] nvarchar(max) NULL,
        [call_put] nvarchar(max) NULL,
        [total_trade_vol] float NULL,
        [rank_no] nvarchar(max) NULL,
        [org_name] nvarchar(max) NULL,
        [trade_vol] float NULL,
        [vol_ratio] float NULL,
        [PayloadJson] nvarchar(max) NOT NULL DEFAULT N'{}',
        [SyncedAtUtc] nvarchar(max) NOT NULL,
        CONSTRAINT [PK_opt_vol_org] PRIMARY KEY ([RowKey])
    );
END;

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[opt_vol_org]', N'U') AND [name] = N'IX_opt_vol_org_StockCode')
CREATE INDEX [IX_opt_vol_org_StockCode] ON [dbo].[opt_vol_org] ([StockCode]);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[opt_vol_org]', N'U') AND [name] = N'IX_opt_vol_org_DataDate')
CREATE INDEX [IX_opt_vol_org_DataDate] ON [dbo].[opt_vol_org] ([DataDate]);
