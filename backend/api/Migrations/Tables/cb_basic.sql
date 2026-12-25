IF OBJECT_ID(N'[dbo].[cb_basic]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[cb_basic] (
        [RowKey] nvarchar(450) NOT NULL,
        [StockCode] nvarchar(450) NULL,
        [DataDate] nvarchar(450) NULL,
        [bond_full_name] nvarchar(max) NULL,
        [bond_short_name] nvarchar(max) NULL,
        [cb_code] nvarchar(max) NULL,
        [cb_type] nvarchar(max) NULL,
        [stk_code] nvarchar(max) NULL,
        [stk_short_name] nvarchar(max) NULL,
        [maturity] float NULL,
        [par] float NULL,
        [issue_price] float NULL,
        [issue_size] float NULL,
        [remain_size] float NULL,
        [value_date] nvarchar(max) NULL,
        [maturity_date] nvarchar(max) NULL,
        [rate_type] nvarchar(max) NULL,
        [coupon_rate] float NULL,
        [add_rate] float NULL,
        [pay_per_year] bigint NULL,
        [list_date] nvarchar(max) NULL,
        [delist_date] nvarchar(max) NULL,
        [exchange] nvarchar(max) NULL,
        [conv_start_date] nvarchar(max) NULL,
        [conv_end_date] nvarchar(max) NULL,
        [conv_stop_date] nvarchar(max) NULL,
        [first_conv_price] float NULL,
        [conv_price] float NULL,
        [rate_clause] nvarchar(max) NULL,
        [put_clause] nvarchar(max) NULL,
        [maturity_call_price] float NULL,
        [maturity_put_price] float NULL,
        [call_clause] nvarchar(max) NULL,
        [reset_clause] nvarchar(max) NULL,
        [conv_clause] nvarchar(max) NULL,
        [guarantor] nvarchar(max) NULL,
        [guarantee_type] nvarchar(max) NULL,
        [issue_rating] nvarchar(max) NULL,
        [newest_rating] nvarchar(max) NULL,
        [rating_comp] nvarchar(max) NULL,
        [PayloadJson] nvarchar(max) NOT NULL DEFAULT N'{}',
        [SyncedAtUtc] nvarchar(max) NOT NULL,
        CONSTRAINT [PK_cb_basic] PRIMARY KEY ([RowKey])
    );
END;

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[cb_basic]', N'U') AND [name] = N'IX_cb_basic_StockCode')
CREATE INDEX [IX_cb_basic_StockCode] ON [dbo].[cb_basic] ([StockCode]);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[cb_basic]', N'U') AND [name] = N'IX_cb_basic_DataDate')
CREATE INDEX [IX_cb_basic_DataDate] ON [dbo].[cb_basic] ([DataDate]);
