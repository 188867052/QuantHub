IF OBJECT_ID(N'[dbo].[lixinger_cn_dividend]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[lixinger_cn_dividend] (
        [RowKey] nvarchar(450) NOT NULL,
        [StockCode] nvarchar(450) NULL,
        [DataDate] nvarchar(450) NULL,
        [date] nvarchar(max) NULL,
        [fsEndDate] nvarchar(max) NULL,
        [currency] nvarchar(max) NULL,
        [registerDate] nvarchar(max) NULL,
        [exDate] nvarchar(max) NULL,
        [paymentDate] nvarchar(max) NULL,
        [bonusSharesFromProfit] bigint NULL,
        [bonusSharesFromCapitalReserve] bigint NULL,
        [dividend] float NULL,
        [dividendAmount] bigint NULL,
        [marketDividendAmount] bigint NULL,
        [PayloadJson] nvarchar(max) NOT NULL DEFAULT N'{}',
        [SyncedAtUtc] nvarchar(max) NOT NULL,
        CONSTRAINT [PK_lixinger_cn_dividend] PRIMARY KEY ([RowKey])
    );
END;

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[lixinger_cn_dividend]', N'U') AND [name] = N'IX_lixinger_cn_dividend_StockCode')
CREATE INDEX [IX_lixinger_cn_dividend_StockCode] ON [dbo].[lixinger_cn_dividend] ([StockCode]);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[lixinger_cn_dividend]', N'U') AND [name] = N'IX_lixinger_cn_dividend_DataDate')
CREATE INDEX [IX_lixinger_cn_dividend_DataDate] ON [dbo].[lixinger_cn_dividend] ([DataDate]);
