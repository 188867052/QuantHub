IF OBJECT_ID(N'[dbo].[stk_holdertrade]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[stk_holdertrade] (
        [RowKey] nvarchar(450) NOT NULL,
        [StockCode] nvarchar(450) NULL,
        [DataDate] nvarchar(450) NULL,
        [ann_date] nvarchar(max) NULL,
        [holder_name] nvarchar(max) NULL,
        [holder_type] nvarchar(max) NULL,
        [in_de] nvarchar(max) NULL,
        [change_vol] float NULL,
        [change_ratio] float NULL,
        [after_share] float NULL,
        [after_ratio] float NULL,
        [avg_price] float NULL,
        [total_share] float NULL,
        [begin_date] nvarchar(max) NULL,
        [close_date] nvarchar(max) NULL,
        [cur_stage] nvarchar(max) NULL,
        [PayloadJson] nvarchar(max) NOT NULL DEFAULT N'{}',
        [SyncedAtUtc] nvarchar(max) NOT NULL,
        CONSTRAINT [PK_stk_holdertrade] PRIMARY KEY ([RowKey])
    );
END;

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[stk_holdertrade]', N'U') AND [name] = N'IX_stk_holdertrade_StockCode')
CREATE INDEX [IX_stk_holdertrade_StockCode] ON [dbo].[stk_holdertrade] ([StockCode]);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[stk_holdertrade]', N'U') AND [name] = N'IX_stk_holdertrade_DataDate')
CREATE INDEX [IX_stk_holdertrade_DataDate] ON [dbo].[stk_holdertrade] ([DataDate]);
