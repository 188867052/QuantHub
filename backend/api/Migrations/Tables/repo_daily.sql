IF OBJECT_ID(N'[dbo].[repo_daily]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[repo_daily] (
        [RowKey] nvarchar(450) NOT NULL,
        [StockCode] nvarchar(450) NULL,
        [DataDate] nvarchar(450) NULL,
        [repo_maturity] nvarchar(max) NULL,
        [pre_close] float NULL,
        [open] float NULL,
        [high] float NULL,
        [low] float NULL,
        [close] float NULL,
        [weight] float NULL,
        [weight_r] float NULL,
        [amount] float NULL,
        [num] bigint NULL,
        [PayloadJson] nvarchar(max) NOT NULL DEFAULT N'{}',
        [SyncedAtUtc] nvarchar(max) NOT NULL,
        CONSTRAINT [PK_repo_daily] PRIMARY KEY ([RowKey])
    );
END;

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[repo_daily]', N'U') AND [name] = N'IX_repo_daily_StockCode')
CREATE INDEX [IX_repo_daily_StockCode] ON [dbo].[repo_daily] ([StockCode]);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[repo_daily]', N'U') AND [name] = N'IX_repo_daily_DataDate')
CREATE INDEX [IX_repo_daily_DataDate] ON [dbo].[repo_daily] ([DataDate]);
