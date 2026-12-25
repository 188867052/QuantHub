IF OBJECT_ID(N'[dbo].[ths_hot]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[ths_hot] (
        [RowKey] nvarchar(450) NOT NULL,
        [StockCode] nvarchar(450) NULL,
        [DataDate] nvarchar(450) NULL,
        [data_type] nvarchar(max) NULL,
        [ts_name] nvarchar(max) NULL,
        [rank] bigint NULL,
        [pct_change] float NULL,
        [current_price] float NULL,
        [concept] nvarchar(max) NULL,
        [rank_reason] nvarchar(max) NULL,
        [hot] float NULL,
        [rank_time] nvarchar(max) NULL,
        [PayloadJson] nvarchar(max) NOT NULL DEFAULT N'{}',
        [SyncedAtUtc] nvarchar(max) NOT NULL,
        CONSTRAINT [PK_ths_hot] PRIMARY KEY ([RowKey])
    );
END;

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[ths_hot]', N'U') AND [name] = N'IX_ths_hot_StockCode')
CREATE INDEX [IX_ths_hot_StockCode] ON [dbo].[ths_hot] ([StockCode]);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[ths_hot]', N'U') AND [name] = N'IX_ths_hot_DataDate')
CREATE INDEX [IX_ths_hot_DataDate] ON [dbo].[ths_hot] ([DataDate]);
