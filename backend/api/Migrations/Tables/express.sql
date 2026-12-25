IF OBJECT_ID(N'[dbo].[express]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[express] (
        [RowKey] nvarchar(450) NOT NULL,
        [StockCode] nvarchar(450) NULL,
        [DataDate] nvarchar(450) NULL,
        [ann_date] nvarchar(max) NULL,
        [end_date] nvarchar(max) NULL,
        [revenue] float NULL,
        [operate_profit] float NULL,
        [total_profit] float NULL,
        [n_income] float NULL,
        [total_assets] float NULL,
        [total_hldr_eqy_exc_min_int] float NULL,
        [diluted_eps] float NULL,
        [diluted_roe] float NULL,
        [yoy_net_profit] float NULL,
        [bps] float NULL,
        [yoy_sales] float NULL,
        [yoy_op] float NULL,
        [yoy_tp] float NULL,
        [yoy_dedu_np] float NULL,
        [yoy_eps] float NULL,
        [yoy_roe] float NULL,
        [growth_assets] float NULL,
        [yoy_equity] float NULL,
        [growth_bps] float NULL,
        [or_last_year] float NULL,
        [op_last_year] float NULL,
        [tp_last_year] float NULL,
        [np_last_year] float NULL,
        [eps_last_year] float NULL,
        [open_net_assets] float NULL,
        [open_bps] float NULL,
        [perf_summary] nvarchar(max) NULL,
        [is_audit] bigint NULL,
        [remark] nvarchar(max) NULL,
        [PayloadJson] nvarchar(max) NOT NULL DEFAULT N'{}',
        [SyncedAtUtc] nvarchar(max) NOT NULL,
        CONSTRAINT [PK_express] PRIMARY KEY ([RowKey])
    );
END;

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[express]', N'U') AND [name] = N'IX_express_StockCode')
CREATE INDEX [IX_express_StockCode] ON [dbo].[express] ([StockCode]);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[express]', N'U') AND [name] = N'IX_express_DataDate')
CREATE INDEX [IX_express_DataDate] ON [dbo].[express] ([DataDate]);
