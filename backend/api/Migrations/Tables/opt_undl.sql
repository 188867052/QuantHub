IF OBJECT_ID(N'[dbo].[opt_undl]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[opt_undl] (
        [RowKey] nvarchar(450) NOT NULL,
        [StockCode] nvarchar(450) NULL,
        [DataDate] nvarchar(450) NULL,
        [undl_code] nvarchar(max) NULL,
        [ulacode] nvarchar(max) NULL,
        [undl_name] nvarchar(max) NULL,
        [opt_name] nvarchar(max) NULL,
        [effect_date] nvarchar(max) NULL,
        [out_date] nvarchar(max) NULL,
        [exchange] nvarchar(max) NULL,
        [call_put] nvarchar(max) NULL,
        [opt_type] nvarchar(max) NULL,
        [contract_size] float NULL,
        [order_unit] nvarchar(max) NULL,
        [expire_month_rule] nvarchar(max) NULL,
        [strike_rule] nvarchar(max) NULL,
        [exercise_type] nvarchar(max) NULL,
        [settle_type] nvarchar(max) NULL,
        [exercise_date_desc] nvarchar(max) NULL,
        [trade_time_desc] nvarchar(max) NULL,
        [tick] float NULL,
        [price_limit_rule] nvarchar(max) NULL,
        [opt_status] nvarchar(max) NULL,
        [contract_size_unit] nvarchar(max) NULL,
        [PayloadJson] nvarchar(max) NOT NULL DEFAULT N'{}',
        [SyncedAtUtc] nvarchar(max) NOT NULL,
        CONSTRAINT [PK_opt_undl] PRIMARY KEY ([RowKey])
    );
END;

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[opt_undl]', N'U') AND [name] = N'IX_opt_undl_StockCode')
CREATE INDEX [IX_opt_undl_StockCode] ON [dbo].[opt_undl] ([StockCode]);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[opt_undl]', N'U') AND [name] = N'IX_opt_undl_DataDate')
CREATE INDEX [IX_opt_undl_DataDate] ON [dbo].[opt_undl] ([DataDate]);
