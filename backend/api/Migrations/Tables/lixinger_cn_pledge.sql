IF OBJECT_ID(N'[dbo].[lixinger_cn_pledge]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[lixinger_cn_pledge] (
        [RowKey] nvarchar(450) NOT NULL,
        [StockCode] nvarchar(450) NULL,
        [DataDate] nvarchar(450) NULL,
        [date] nvarchar(max) NULL,
        [pledgor] nvarchar(max) NULL,
        [pledgee] nvarchar(max) NULL,
        [pledgeMatters] nvarchar(max) NULL,
        [pledgeSharesNature] nvarchar(max) NULL,
        [pledgeAmount] bigint NULL,
        [pledgePercentageOfTotalEquity] float NULL,
        [pledgeStartDate] nvarchar(max) NULL,
        [pledgeEndDate] nvarchar(max) NULL,
        [accumulatedPledgePercentageOfTotalEquity] float NULL,
        [PayloadJson] nvarchar(max) NOT NULL DEFAULT N'{}',
        [SyncedAtUtc] nvarchar(max) NOT NULL,
        CONSTRAINT [PK_lixinger_cn_pledge] PRIMARY KEY ([RowKey])
    );
END;

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[lixinger_cn_pledge]', N'U') AND [name] = N'IX_lixinger_cn_pledge_StockCode')
CREATE INDEX [IX_lixinger_cn_pledge_StockCode] ON [dbo].[lixinger_cn_pledge] ([StockCode]);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[lixinger_cn_pledge]', N'U') AND [name] = N'IX_lixinger_cn_pledge_DataDate')
CREATE INDEX [IX_lixinger_cn_pledge_DataDate] ON [dbo].[lixinger_cn_pledge] ([DataDate]);
