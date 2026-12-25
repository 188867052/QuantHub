IF OBJECT_ID(N'[dbo].[dividend]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[dividend] (
        [RowKey] nvarchar(450) NOT NULL,
        [StockCode] nvarchar(450) NULL,
        [DataDate] nvarchar(450) NULL,
        [end_date] nvarchar(max) NULL,
        [ann_date] nvarchar(max) NULL,
        [div_proc] nvarchar(max) NULL,
        [stk_div] float NULL,
        [stk_bo_rate] float NULL,
        [stk_co_rate] float NULL,
        [cash_div] float NULL,
        [cash_div_tax] float NULL,
        [record_date] nvarchar(max) NULL,
        [ex_date] nvarchar(max) NULL,
        [pay_date] nvarchar(max) NULL,
        [div_listdate] nvarchar(max) NULL,
        [imp_ann_date] nvarchar(max) NULL,
        [base_date] nvarchar(max) NULL,
        [base_share] float NULL,
        [PayloadJson] nvarchar(max) NOT NULL DEFAULT N'{}',
        [SyncedAtUtc] nvarchar(max) NOT NULL,
        CONSTRAINT [PK_dividend] PRIMARY KEY ([RowKey])
    );
END;

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[dividend]', N'U') AND [name] = N'IX_dividend_StockCode')
CREATE INDEX [IX_dividend_StockCode] ON [dbo].[dividend] ([StockCode]);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[dividend]', N'U') AND [name] = N'IX_dividend_DataDate')
CREATE INDEX [IX_dividend_DataDate] ON [dbo].[dividend] ([DataDate]);
