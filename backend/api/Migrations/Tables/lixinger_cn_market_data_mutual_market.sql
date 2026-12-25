IF OBJECT_ID(N'[dbo].[lixinger_cn_market_data_mutual_market]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[lixinger_cn_market_data_mutual_market] (
        [RowKey] nvarchar(450) NOT NULL,
        [StockCode] nvarchar(450) NULL,
        [DataDate] nvarchar(450) NULL,
        [date] nvarchar(max) NULL,
        [mutualMarketType] nvarchar(max) NULL,
        [exchange] nvarchar(max) NULL,
        [currency] nvarchar(max) NULL,
        [totalTurnover] bigint NULL,
        [totalTradeCount] bigint NULL,
        [netBuyAmount] nvarchar(max) NULL,
        [dailyTopTenList] nvarchar(max) NULL,
        [PayloadJson] nvarchar(max) NOT NULL DEFAULT N'{}',
        [SyncedAtUtc] nvarchar(max) NOT NULL,
        CONSTRAINT [PK_lixinger_cn_market_data_mutual_market] PRIMARY KEY ([RowKey])
    );
END;

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[lixinger_cn_market_data_mutual_market]', N'U') AND [name] = N'IX_lixinger_cn_market_data_mutual_market_StockCode')
CREATE INDEX [IX_lixinger_cn_market_data_mutual_market_StockCode] ON [dbo].[lixinger_cn_market_data_mutual_market] ([StockCode]);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[lixinger_cn_market_data_mutual_market]', N'U') AND [name] = N'IX_lixinger_cn_market_data_mutual_market_DataDate')
CREATE INDEX [IX_lixinger_cn_market_data_mutual_market_DataDate] ON [dbo].[lixinger_cn_market_data_mutual_market] ([DataDate]);
