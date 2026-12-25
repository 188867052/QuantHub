IF OBJECT_ID(N'[dbo].[index_dailybasic]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[index_dailybasic] (
        [RowKey] nvarchar(450) NOT NULL,
        [StockCode] nvarchar(450) NULL,
        [DataDate] nvarchar(450) NULL,
        [total_mv] float NULL,
        [float_mv] float NULL,
        [total_share] float NULL,
        [float_share] float NULL,
        [free_share] float NULL,
        [turnover_rate] float NULL,
        [turnover_rate_f] float NULL,
        [pe] float NULL,
        [pe_ttm] float NULL,
        [pb] float NULL,
        [PayloadJson] nvarchar(max) NOT NULL DEFAULT N'{}',
        [SyncedAtUtc] nvarchar(max) NOT NULL,
        CONSTRAINT [PK_index_dailybasic] PRIMARY KEY ([RowKey])
    );
END;

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[index_dailybasic]', N'U') AND [name] = N'IX_index_dailybasic_StockCode')
CREATE INDEX [IX_index_dailybasic_StockCode] ON [dbo].[index_dailybasic] ([StockCode]);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[index_dailybasic]', N'U') AND [name] = N'IX_index_dailybasic_DataDate')
CREATE INDEX [IX_index_dailybasic_DataDate] ON [dbo].[index_dailybasic] ([DataDate]);
