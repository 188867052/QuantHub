IF OBJECT_ID(N'[dbo].[margin_mkt_m]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[margin_mkt_m] (
        [RowKey] nvarchar(450) NOT NULL,
        [StockCode] nvarchar(450) NULL,
        [DataDate] nvarchar(450) NULL,
        [month] nvarchar(max) NULL,
        [tgt_sec_cnt] nvarchar(max) NULL,
        [rzmre] float NULL,
        [rq_mre_amt] float NULL,
        [rzrq_mre_amt] float NULL,
        [rzye] float NULL,
        [rqye] float NULL,
        [rzrqye] float NULL,
        [broker_cnt] nvarchar(max) NULL,
        [dept_cnt] nvarchar(max) NULL,
        [end_acct_cnt] float NULL,
        [new_acct_cnt] float NULL,
        [margin_stk_val] float NULL,
        [margin_bond_fund] float NULL,
        [margin_sec_val] float NULL,
        [margin_cash] float NULL,
        [margin_other_val] float NULL,
        [margin_total_val] float NULL,
        [avg_maint_ratio] float NULL,
        [PayloadJson] nvarchar(max) NOT NULL DEFAULT N'{}',
        [SyncedAtUtc] nvarchar(max) NOT NULL,
        CONSTRAINT [PK_margin_mkt_m] PRIMARY KEY ([RowKey])
    );
END;

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[margin_mkt_m]', N'U') AND [name] = N'IX_margin_mkt_m_StockCode')
CREATE INDEX [IX_margin_mkt_m_StockCode] ON [dbo].[margin_mkt_m] ([StockCode]);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[margin_mkt_m]', N'U') AND [name] = N'IX_margin_mkt_m_DataDate')
CREATE INDEX [IX_margin_mkt_m_DataDate] ON [dbo].[margin_mkt_m] ([DataDate]);
