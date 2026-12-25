IF OBJECT_ID(N'[dbo].[fut_basic]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[fut_basic] (
        [RowKey] nvarchar(450) NOT NULL,
        [StockCode] nvarchar(450) NULL,
        [DataDate] nvarchar(450) NULL,
        [symbol] nvarchar(max) NULL,
        [exchange] nvarchar(max) NULL,
        [name] nvarchar(max) NULL,
        [fut_code] nvarchar(max) NULL,
        [multiplier] float NULL,
        [trade_unit] nvarchar(max) NULL,
        [per_unit] float NULL,
        [quote_unit] nvarchar(max) NULL,
        [quote_unit_desc] nvarchar(max) NULL,
        [d_mode_desc] nvarchar(max) NULL,
        [list_date] nvarchar(max) NULL,
        [delist_date] nvarchar(max) NULL,
        [d_month] nvarchar(max) NULL,
        [last_ddate] nvarchar(max) NULL,
        [trade_time_desc] nvarchar(max) NULL,
        [PayloadJson] nvarchar(max) NOT NULL DEFAULT N'{}',
        [SyncedAtUtc] nvarchar(max) NOT NULL,
        CONSTRAINT [PK_fut_basic] PRIMARY KEY ([RowKey])
    );
END;

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[fut_basic]', N'U') AND [name] = N'IX_fut_basic_StockCode')
CREATE INDEX [IX_fut_basic_StockCode] ON [dbo].[fut_basic] ([StockCode]);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[fut_basic]', N'U') AND [name] = N'IX_fut_basic_DataDate')
CREATE INDEX [IX_fut_basic_DataDate] ON [dbo].[fut_basic] ([DataDate]);
