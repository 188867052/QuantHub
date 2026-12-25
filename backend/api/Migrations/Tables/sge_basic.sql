IF OBJECT_ID(N'[dbo].[sge_basic]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[sge_basic] (
        [RowKey] nvarchar(450) NOT NULL,
        [StockCode] nvarchar(450) NULL,
        [DataDate] nvarchar(450) NULL,
        [ts_name] nvarchar(max) NULL,
        [trade_type] nvarchar(max) NULL,
        [t_unit] float NULL,
        [p_unit] float NULL,
        [min_change] float NULL,
        [price_limit] float NULL,
        [min_vol] bigint NULL,
        [max_vol] bigint NULL,
        [trade_mode] nvarchar(max) NULL,
        [margin_rate] float NULL,
        [liq_rate] float NULL,
        [trade_time] nvarchar(max) NULL,
        [list_date] nvarchar(max) NULL,
        [PayloadJson] nvarchar(max) NOT NULL DEFAULT N'{}',
        [SyncedAtUtc] nvarchar(max) NOT NULL,
        CONSTRAINT [PK_sge_basic] PRIMARY KEY ([RowKey])
    );
END;

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[sge_basic]', N'U') AND [name] = N'IX_sge_basic_StockCode')
CREATE INDEX [IX_sge_basic_StockCode] ON [dbo].[sge_basic] ([StockCode]);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[sge_basic]', N'U') AND [name] = N'IX_sge_basic_DataDate')
CREATE INDEX [IX_sge_basic_DataDate] ON [dbo].[sge_basic] ([DataDate]);
