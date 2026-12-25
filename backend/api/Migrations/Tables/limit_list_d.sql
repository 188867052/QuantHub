IF OBJECT_ID(N'[dbo].[limit_list_d]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[limit_list_d] (
        [RowKey] nvarchar(450) NOT NULL,
        [StockCode] nvarchar(450) NULL,
        [DataDate] nvarchar(450) NULL,
        [industry] nvarchar(max) NULL,
        [name] nvarchar(max) NULL,
        [close] float NULL,
        [pct_chg] float NULL,
        [amount] float NULL,
        [limit_amount] float NULL,
        [float_mv] float NULL,
        [total_mv] float NULL,
        [turnover_ratio] float NULL,
        [fd_amount] float NULL,
        [first_time] nvarchar(max) NULL,
        [last_time] nvarchar(max) NULL,
        [open_times] bigint NULL,
        [up_stat] nvarchar(max) NULL,
        [limit_times] bigint NULL,
        [limit] nvarchar(max) NULL,
        [PayloadJson] nvarchar(max) NOT NULL DEFAULT N'{}',
        [SyncedAtUtc] nvarchar(max) NOT NULL,
        CONSTRAINT [PK_limit_list_d] PRIMARY KEY ([RowKey])
    );
END;

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[limit_list_d]', N'U') AND [name] = N'IX_limit_list_d_StockCode')
CREATE INDEX [IX_limit_list_d_StockCode] ON [dbo].[limit_list_d] ([StockCode]);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[limit_list_d]', N'U') AND [name] = N'IX_limit_list_d_DataDate')
CREATE INDEX [IX_limit_list_d_DataDate] ON [dbo].[limit_list_d] ([DataDate]);
