IF OBJECT_ID(N'[dbo].[fut_rcpt_mat]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[fut_rcpt_mat] (
        [RowKey] nvarchar(450) NOT NULL,
        [StockCode] nvarchar(450) NULL,
        [DataDate] nvarchar(450) NULL,
        [exchange] nvarchar(max) NULL,
        [fut_code] nvarchar(max) NULL,
        [fut_name] nvarchar(max) NULL,
        [unit] nvarchar(max) NULL,
        [cur_month] float NULL,
        [next_month] float NULL,
        [next_two_month] float NULL,
        [PayloadJson] nvarchar(max) NOT NULL DEFAULT N'{}',
        [SyncedAtUtc] nvarchar(max) NOT NULL,
        CONSTRAINT [PK_fut_rcpt_mat] PRIMARY KEY ([RowKey])
    );
END;

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[fut_rcpt_mat]', N'U') AND [name] = N'IX_fut_rcpt_mat_StockCode')
CREATE INDEX [IX_fut_rcpt_mat_StockCode] ON [dbo].[fut_rcpt_mat] ([StockCode]);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[fut_rcpt_mat]', N'U') AND [name] = N'IX_fut_rcpt_mat_DataDate')
CREATE INDEX [IX_fut_rcpt_mat_DataDate] ON [dbo].[fut_rcpt_mat] ([DataDate]);
