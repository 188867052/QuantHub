IF OBJECT_ID(N'[dbo].[stk_ah_comparison]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[stk_ah_comparison] (
        [RowKey] nvarchar(450) NOT NULL,
        [StockCode] nvarchar(450) NULL,
        [DataDate] nvarchar(450) NULL,
        [hk_code] nvarchar(max) NULL,
        [hk_name] nvarchar(max) NULL,
        [hk_pct_chg] float NULL,
        [hk_close] float NULL,
        [name] nvarchar(max) NULL,
        [close] float NULL,
        [pct_chg] float NULL,
        [ah_comparison] float NULL,
        [ah_premium] float NULL,
        [PayloadJson] nvarchar(max) NOT NULL DEFAULT N'{}',
        [SyncedAtUtc] nvarchar(max) NOT NULL,
        CONSTRAINT [PK_stk_ah_comparison] PRIMARY KEY ([RowKey])
    );
END;

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[stk_ah_comparison]', N'U') AND [name] = N'IX_stk_ah_comparison_StockCode')
CREATE INDEX [IX_stk_ah_comparison_StockCode] ON [dbo].[stk_ah_comparison] ([StockCode]);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[stk_ah_comparison]', N'U') AND [name] = N'IX_stk_ah_comparison_DataDate')
CREATE INDEX [IX_stk_ah_comparison_DataDate] ON [dbo].[stk_ah_comparison] ([DataDate]);
