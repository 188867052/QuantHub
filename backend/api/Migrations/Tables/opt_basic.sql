IF OBJECT_ID(N'[dbo].[opt_basic]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[opt_basic] (
        [RowKey] nvarchar(450) NOT NULL,
        [StockCode] nvarchar(450) NULL,
        [DataDate] nvarchar(450) NULL,
        [symbol] nvarchar(max) NULL,
        [exchange] nvarchar(max) NULL,
        [name] nvarchar(max) NULL,
        [per_unit] nvarchar(max) NULL,
        [opt_code] nvarchar(max) NULL,
        [opt_type] nvarchar(max) NULL,
        [call_put] nvarchar(max) NULL,
        [exercise_type] nvarchar(max) NULL,
        [exercise_price] float NULL,
        [opt_multiplier] float NULL,
        [s_month] nvarchar(max) NULL,
        [maturity_date] nvarchar(max) NULL,
        [list_price] float NULL,
        [list_date] nvarchar(max) NULL,
        [delist_date] nvarchar(max) NULL,
        [last_edate] nvarchar(max) NULL,
        [last_ddate] nvarchar(max) NULL,
        [quote_unit] nvarchar(max) NULL,
        [min_price_chg] nvarchar(max) NULL,
        [PayloadJson] nvarchar(max) NOT NULL DEFAULT N'{}',
        [SyncedAtUtc] nvarchar(max) NOT NULL,
        CONSTRAINT [PK_opt_basic] PRIMARY KEY ([RowKey])
    );
END;

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[opt_basic]', N'U') AND [name] = N'IX_opt_basic_StockCode')
CREATE INDEX [IX_opt_basic_StockCode] ON [dbo].[opt_basic] ([StockCode]);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[opt_basic]', N'U') AND [name] = N'IX_opt_basic_DataDate')
CREATE INDEX [IX_opt_basic_DataDate] ON [dbo].[opt_basic] ([DataDate]);
