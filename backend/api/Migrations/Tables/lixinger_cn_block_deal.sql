IF OBJECT_ID(N'[dbo].[lixinger_cn_block_deal]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[lixinger_cn_block_deal] (
        [RowKey] nvarchar(450) NOT NULL,
        [StockCode] nvarchar(450) NULL,
        [DataDate] nvarchar(450) NULL,
        [date] nvarchar(max) NULL,
        [buyBranch] nvarchar(max) NULL,
        [sellBranch] nvarchar(max) NULL,
        [tradingPrice] float NULL,
        [tradingVolume] bigint NULL,
        [tradingAmount] bigint NULL,
        [discountRate] float NULL,
        [PayloadJson] nvarchar(max) NOT NULL DEFAULT N'{}',
        [SyncedAtUtc] nvarchar(max) NOT NULL,
        CONSTRAINT [PK_lixinger_cn_block_deal] PRIMARY KEY ([RowKey])
    );
END;

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[lixinger_cn_block_deal]', N'U') AND [name] = N'IX_lixinger_cn_block_deal_StockCode')
CREATE INDEX [IX_lixinger_cn_block_deal_StockCode] ON [dbo].[lixinger_cn_block_deal] ([StockCode]);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[lixinger_cn_block_deal]', N'U') AND [name] = N'IX_lixinger_cn_block_deal_DataDate')
CREATE INDEX [IX_lixinger_cn_block_deal_DataDate] ON [dbo].[lixinger_cn_block_deal] ([DataDate]);
