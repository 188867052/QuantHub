IF OBJECT_ID(N'[dbo].[stk_surv]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[stk_surv] (
        [RowKey] nvarchar(450) NOT NULL,
        [StockCode] nvarchar(450) NULL,
        [DataDate] nvarchar(450) NULL,
        [name] nvarchar(max) NULL,
        [surv_date] nvarchar(max) NULL,
        [fund_visitors] nvarchar(max) NULL,
        [rece_place] nvarchar(max) NULL,
        [rece_mode] nvarchar(max) NULL,
        [rece_org] nvarchar(max) NULL,
        [org_type] nvarchar(max) NULL,
        [comp_rece] nvarchar(max) NULL,
        [content] nvarchar(max) NULL,
        [PayloadJson] nvarchar(max) NOT NULL DEFAULT N'{}',
        [SyncedAtUtc] nvarchar(max) NOT NULL,
        CONSTRAINT [PK_stk_surv] PRIMARY KEY ([RowKey])
    );
END;

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[stk_surv]', N'U') AND [name] = N'IX_stk_surv_StockCode')
CREATE INDEX [IX_stk_surv_StockCode] ON [dbo].[stk_surv] ([StockCode]);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[stk_surv]', N'U') AND [name] = N'IX_stk_surv_DataDate')
CREATE INDEX [IX_stk_surv_DataDate] ON [dbo].[stk_surv] ([DataDate]);
