IF OBJECT_ID(N'[dbo].[cb_issue]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[cb_issue] (
        [RowKey] nvarchar(450) NOT NULL,
        [StockCode] nvarchar(450) NULL,
        [DataDate] nvarchar(450) NULL,
        [ann_date] nvarchar(max) NULL,
        [res_ann_date] nvarchar(max) NULL,
        [plan_issue_size] float NULL,
        [issue_size] float NULL,
        [issue_price] float NULL,
        [issue_type] nvarchar(max) NULL,
        [issue_cost] float NULL,
        [onl_code] nvarchar(max) NULL,
        [onl_name] nvarchar(max) NULL,
        [onl_date] nvarchar(max) NULL,
        [onl_size] float NULL,
        [onl_pch_vol] float NULL,
        [onl_pch_num] bigint NULL,
        [onl_pch_excess] float NULL,
        [onl_winning_rate] float NULL,
        [shd_ration_code] nvarchar(max) NULL,
        [shd_ration_name] nvarchar(max) NULL,
        [shd_ration_date] nvarchar(max) NULL,
        [shd_ration_record_date] nvarchar(max) NULL,
        [shd_ration_pay_date] nvarchar(max) NULL,
        [shd_ration_price] float NULL,
        [shd_ration_ratio] float NULL,
        [shd_ration_size] float NULL,
        [shd_ration_vol] float NULL,
        [shd_ration_num] bigint NULL,
        [shd_ration_excess] float NULL,
        [offl_size] float NULL,
        [offl_deposit] float NULL,
        [offl_pch_vol] float NULL,
        [offl_pch_num] bigint NULL,
        [offl_pch_excess] float NULL,
        [offl_winning_rate] float NULL,
        [lead_underwriter] nvarchar(max) NULL,
        [lead_underwriter_vol] float NULL,
        [PayloadJson] nvarchar(max) NOT NULL DEFAULT N'{}',
        [SyncedAtUtc] nvarchar(max) NOT NULL,
        CONSTRAINT [PK_cb_issue] PRIMARY KEY ([RowKey])
    );
END;

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[cb_issue]', N'U') AND [name] = N'IX_cb_issue_StockCode')
CREATE INDEX [IX_cb_issue_StockCode] ON [dbo].[cb_issue] ([StockCode]);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[cb_issue]', N'U') AND [name] = N'IX_cb_issue_DataDate')
CREATE INDEX [IX_cb_issue_DataDate] ON [dbo].[cb_issue] ([DataDate]);
