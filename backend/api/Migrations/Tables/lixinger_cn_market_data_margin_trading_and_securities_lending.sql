IF OBJECT_ID(N'[dbo].[lixinger_cn_market_data_margin_trading_and_securities_lending]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[lixinger_cn_market_data_margin_trading_and_securities_lending] (
        [RowKey] nvarchar(450) NOT NULL,
        [StockCode] nvarchar(450) NULL,
        [DataDate] nvarchar(450) NULL,
        [date] nvarchar(max) NULL,
        [financingPurchaseAmount] bigint NULL,
        [financingRepaymentAmount] nvarchar(max) NULL,
        [financingBalance] bigint NULL,
        [securitiesSellVolume] bigint NULL,
        [securitiesRepaymentVolume] nvarchar(max) NULL,
        [securitiesMargin] bigint NULL,
        [securitiesBalance] bigint NULL,
        [financingSecuritiesBalance] bigint NULL,
        [marginableSecuritiesMarketCap] bigint NULL,
        [guaranteeFundAmount] bigint NULL,
        [totalCollateralAmount] bigint NULL,
        [avgMaintenanceMarginRatio] float NULL,
        [PayloadJson] nvarchar(max) NOT NULL DEFAULT N'{}',
        [SyncedAtUtc] nvarchar(max) NOT NULL,
        CONSTRAINT [PK_lixinger_cn_market_data_margin_trading_and_securities_lending] PRIMARY KEY ([RowKey])
    );
END;

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[lixinger_cn_market_data_margin_trading_and_securities_lending]', N'U') AND [name] = N'IX_lixinger_cn_market_data_margin_trading_and_securities_lending_StockCode')
CREATE INDEX [IX_lixinger_cn_market_data_margin_trading_and_securities_lending_StockCode] ON [dbo].[lixinger_cn_market_data_margin_trading_and_securities_lending] ([StockCode]);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[lixinger_cn_market_data_margin_trading_and_securities_lending]', N'U') AND [name] = N'IX_lixinger_cn_market_data_margin_trading_and_securities_lending_DataDate')
CREATE INDEX [IX_lixinger_cn_market_data_margin_trading_and_securities_lending_DataDate] ON [dbo].[lixinger_cn_market_data_margin_trading_and_securities_lending] ([DataDate]);
