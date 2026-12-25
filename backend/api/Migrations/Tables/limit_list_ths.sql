IF OBJECT_ID(N'[dbo].[limit_list_ths]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[limit_list_ths] (
        [RowKey] nvarchar(450) NOT NULL,
        [StockCode] nvarchar(450) NULL,
        [DataDate] nvarchar(450) NULL,
        [name] nvarchar(max) NULL,
        [price] float NULL,
        [pct_chg] float NULL,
        [open_num] bigint NULL,
        [lu_desc] nvarchar(max) NULL,
        [limit_type] nvarchar(max) NULL,
        [tag] nvarchar(max) NULL,
        [status] nvarchar(max) NULL,
        [first_lu_time] nvarchar(max) NULL,
        [last_lu_time] nvarchar(max) NULL,
        [first_ld_time] nvarchar(max) NULL,
        [last_ld_time] nvarchar(max) NULL,
        [limit_order] float NULL,
        [limit_amount] float NULL,
        [turnover_rate] float NULL,
        [free_float] float NULL,
        [lu_limit_order] float NULL,
        [limit_up_suc_rate] float NULL,
        [turnover] float NULL,
        [rise_rate] float NULL,
        [sum_float] float NULL,
        [market_type] nvarchar(max) NULL,
        [PayloadJson] nvarchar(max) NOT NULL DEFAULT N'{}',
        [SyncedAtUtc] nvarchar(max) NOT NULL,
        CONSTRAINT [PK_limit_list_ths] PRIMARY KEY ([RowKey])
    );
END;

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[limit_list_ths]', N'U') AND [name] = N'IX_limit_list_ths_StockCode')
CREATE INDEX [IX_limit_list_ths_StockCode] ON [dbo].[limit_list_ths] ([StockCode]);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[limit_list_ths]', N'U') AND [name] = N'IX_limit_list_ths_DataDate')
CREATE INDEX [IX_limit_list_ths_DataDate] ON [dbo].[limit_list_ths] ([DataDate]);
