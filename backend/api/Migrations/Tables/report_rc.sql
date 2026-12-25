IF OBJECT_ID(N'[dbo].[report_rc]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[report_rc] (
        [RowKey] nvarchar(450) NOT NULL,
        [StockCode] nvarchar(450) NULL,
        [DataDate] nvarchar(450) NULL,
        [name] nvarchar(max) NULL,
        [report_date] nvarchar(max) NULL,
        [report_title] nvarchar(max) NULL,
        [report_type] nvarchar(max) NULL,
        [classify] nvarchar(max) NULL,
        [org_name] nvarchar(max) NULL,
        [author_name] nvarchar(max) NULL,
        [quarter] nvarchar(max) NULL,
        [op_rt] float NULL,
        [op_pr] float NULL,
        [tp] float NULL,
        [np] float NULL,
        [eps] float NULL,
        [pe] float NULL,
        [rd] float NULL,
        [roe] float NULL,
        [ev_ebitda] float NULL,
        [rating] nvarchar(max) NULL,
        [max_price] float NULL,
        [min_price] float NULL,
        [imp_dg] nvarchar(max) NULL,
        [create_time] nvarchar(max) NULL,
        [PayloadJson] nvarchar(max) NOT NULL DEFAULT N'{}',
        [SyncedAtUtc] nvarchar(max) NOT NULL,
        CONSTRAINT [PK_report_rc] PRIMARY KEY ([RowKey])
    );
END;

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[report_rc]', N'U') AND [name] = N'IX_report_rc_StockCode')
CREATE INDEX [IX_report_rc_StockCode] ON [dbo].[report_rc] ([StockCode]);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[report_rc]', N'U') AND [name] = N'IX_report_rc_DataDate')
CREATE INDEX [IX_report_rc_DataDate] ON [dbo].[report_rc] ([DataDate]);
