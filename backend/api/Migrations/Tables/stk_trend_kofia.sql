IF OBJECT_ID(N'[dbo].[stk_trend_kofia]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[stk_trend_kofia] (
        [RowKey] nvarchar(450) NOT NULL,
        [StockCode] nvarchar(450) NULL,
        [DataDate] nvarchar(450) NULL,
        [category] nvarchar(max) NULL,
        [metric] nvarchar(max) NULL,
        [kospi] float NULL,
        [kosdaq] float NULL,
        [k_otc] float NULL,
        [PayloadJson] nvarchar(max) NOT NULL DEFAULT N'{}',
        [SyncedAtUtc] nvarchar(max) NOT NULL,
        CONSTRAINT [PK_stk_trend_kofia] PRIMARY KEY ([RowKey])
    );
END;

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[stk_trend_kofia]', N'U') AND [name] = N'IX_stk_trend_kofia_StockCode')
CREATE INDEX [IX_stk_trend_kofia_StockCode] ON [dbo].[stk_trend_kofia] ([StockCode]);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[stk_trend_kofia]', N'U') AND [name] = N'IX_stk_trend_kofia_DataDate')
CREATE INDEX [IX_stk_trend_kofia_DataDate] ON [dbo].[stk_trend_kofia] ([DataDate]);
