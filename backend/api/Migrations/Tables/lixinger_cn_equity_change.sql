IF OBJECT_ID(N'[dbo].[lixinger_cn_equity_change]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[lixinger_cn_equity_change] (
        [RowKey] nvarchar(450) NOT NULL,
        [StockCode] nvarchar(450) NULL,
        [DataDate] nvarchar(450) NULL,
        [date] nvarchar(max) NULL,
        [declarationDate] nvarchar(max) NULL,
        [changeReason] nvarchar(max) NULL,
        [capitalization] bigint NULL,
        [outstandingSharesA] bigint NULL,
        [limitedSharesA] bigint NULL,
        [changeReasonTypes] nvarchar(max) NULL,
        [capitalizationChangeRatio] bigint NULL,
        [outstandingSharesAChangeRatio] bigint NULL,
        [outstandingSharesHChangeRatio] bigint NULL,
        [limitedSharesAChangeRatio] float NULL,
        [PayloadJson] nvarchar(max) NOT NULL DEFAULT N'{}',
        [SyncedAtUtc] nvarchar(max) NOT NULL,
        CONSTRAINT [PK_lixinger_cn_equity_change] PRIMARY KEY ([RowKey])
    );
END;

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[lixinger_cn_equity_change]', N'U') AND [name] = N'IX_lixinger_cn_equity_change_StockCode')
CREATE INDEX [IX_lixinger_cn_equity_change_StockCode] ON [dbo].[lixinger_cn_equity_change] ([StockCode]);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[lixinger_cn_equity_change]', N'U') AND [name] = N'IX_lixinger_cn_equity_change_DataDate')
CREATE INDEX [IX_lixinger_cn_equity_change_DataDate] ON [dbo].[lixinger_cn_equity_change] ([DataDate]);
