IF OBJECT_ID(N'[dbo].[lixinger_cn_senior_executive_shares_change]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[lixinger_cn_senior_executive_shares_change] (
        [RowKey] nvarchar(450) NOT NULL,
        [StockCode] nvarchar(450) NULL,
        [DataDate] nvarchar(450) NULL,
        [shareholderName] nvarchar(max) NULL,
        [relationBetweenES] nvarchar(max) NULL,
        [executiveName] nvarchar(max) NULL,
        [duty] nvarchar(max) NULL,
        [beforeChangeShares] bigint NULL,
        [changedShares] bigint NULL,
        [afterChangeShares] bigint NULL,
        [avgPrice] float NULL,
        [changeReason] nvarchar(max) NULL,
        [date] nvarchar(max) NULL,
        [changedSharesForCapitalizationProportion] bigint NULL,
        [sharesChangeAmount] bigint NULL,
        [PayloadJson] nvarchar(max) NOT NULL DEFAULT N'{}',
        [SyncedAtUtc] nvarchar(max) NOT NULL,
        CONSTRAINT [PK_lixinger_cn_senior_executive_shares_change] PRIMARY KEY ([RowKey])
    );
END;

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[lixinger_cn_senior_executive_shares_change]', N'U') AND [name] = N'IX_lixinger_cn_senior_executive_shares_change_StockCode')
CREATE INDEX [IX_lixinger_cn_senior_executive_shares_change_StockCode] ON [dbo].[lixinger_cn_senior_executive_shares_change] ([StockCode]);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[lixinger_cn_senior_executive_shares_change]', N'U') AND [name] = N'IX_lixinger_cn_senior_executive_shares_change_DataDate')
CREATE INDEX [IX_lixinger_cn_senior_executive_shares_change_DataDate] ON [dbo].[lixinger_cn_senior_executive_shares_change] ([DataDate]);
