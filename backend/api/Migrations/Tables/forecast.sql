IF OBJECT_ID(N'[dbo].[forecast]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[forecast] (
        [RowKey] nvarchar(450) NOT NULL,
        [StockCode] nvarchar(450) NULL,
        [DataDate] nvarchar(450) NULL,
        [ann_date] nvarchar(max) NULL,
        [end_date] nvarchar(max) NULL,
        [type] nvarchar(max) NULL,
        [p_change_min] float NULL,
        [p_change_max] float NULL,
        [net_profit_min] float NULL,
        [net_profit_max] float NULL,
        [last_parent_net] float NULL,
        [first_ann_date] nvarchar(max) NULL,
        [summary] nvarchar(max) NULL,
        [change_reason] nvarchar(max) NULL,
        [PayloadJson] nvarchar(max) NOT NULL DEFAULT N'{}',
        [SyncedAtUtc] nvarchar(max) NOT NULL,
        CONSTRAINT [PK_forecast] PRIMARY KEY ([RowKey])
    );
END;

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[forecast]', N'U') AND [name] = N'IX_forecast_StockCode')
CREATE INDEX [IX_forecast_StockCode] ON [dbo].[forecast] ([StockCode]);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[forecast]', N'U') AND [name] = N'IX_forecast_DataDate')
CREATE INDEX [IX_forecast_DataDate] ON [dbo].[forecast] ([DataDate]);
