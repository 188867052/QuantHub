IF OBJECT_ID(N'[dbo].[daily_basic]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[daily_basic] (
        [RowKey] nvarchar(450) NOT NULL,
        [StockCode] nvarchar(450) NULL,
        [DataDate] nvarchar(450) NULL,
        [close] float NULL,
        [turnover_rate] float NULL,
        [turnover_rate_f] float NULL,
        [volume_ratio] float NULL,
        [pe] float NULL,
        [pe_ttm] float NULL,
        [pb] float NULL,
        [ps] float NULL,
        [ps_ttm] float NULL,
        [dv_ratio] float NULL,
        [dv_ttm] float NULL,
        [total_share] float NULL,
        [float_share] float NULL,
        [free_share] float NULL,
        [total_mv] float NULL,
        [circ_mv] float NULL,
        [limit_status] bigint NULL,
        [PayloadJson] nvarchar(max) NOT NULL DEFAULT N'{}',
        [SyncedAtUtc] nvarchar(max) NOT NULL,
        CONSTRAINT [PK_daily_basic] PRIMARY KEY ([RowKey])
    );
END;

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[daily_basic]', N'U') AND [name] = N'IX_daily_basic_StockCode')
CREATE INDEX [IX_daily_basic_StockCode] ON [dbo].[daily_basic] ([StockCode]);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[daily_basic]', N'U') AND [name] = N'IX_daily_basic_DataDate')
CREATE INDEX [IX_daily_basic_DataDate] ON [dbo].[daily_basic] ([DataDate]);
