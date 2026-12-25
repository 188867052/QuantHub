IF OBJECT_ID(N'[dbo].[lixinger_cn_trading_abnormal]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[lixinger_cn_trading_abnormal] (
        [RowKey] nvarchar(450) NOT NULL,
        [StockCode] nvarchar(450) NULL,
        [DataDate] nvarchar(450) NULL,
        [date] nvarchar(max) NULL,
        [reasonForDisclosure] nvarchar(max) NULL,
        [totalPurchaseAmount] float NULL,
        [institutionBuyAmount] float NULL,
        [totalSellAmount] float NULL,
        [institutionSellAmount] float NULL,
        [institutionBuyCount] bigint NULL,
        [institutionSellCount] bigint NULL,
        [totalNetPurchaseAmount] float NULL,
        [institutionNetPurchaseAmount] float NULL,
        [buyList] nvarchar(max) NULL,
        [sellList] nvarchar(max) NULL,
        [PayloadJson] nvarchar(max) NOT NULL DEFAULT N'{}',
        [SyncedAtUtc] nvarchar(max) NOT NULL,
        CONSTRAINT [PK_lixinger_cn_trading_abnormal] PRIMARY KEY ([RowKey])
    );
END;

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[lixinger_cn_trading_abnormal]', N'U') AND [name] = N'IX_lixinger_cn_trading_abnormal_StockCode')
CREATE INDEX [IX_lixinger_cn_trading_abnormal_StockCode] ON [dbo].[lixinger_cn_trading_abnormal] ([StockCode]);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[lixinger_cn_trading_abnormal]', N'U') AND [name] = N'IX_lixinger_cn_trading_abnormal_DataDate')
CREATE INDEX [IX_lixinger_cn_trading_abnormal_DataDate] ON [dbo].[lixinger_cn_trading_abnormal] ([DataDate]);
