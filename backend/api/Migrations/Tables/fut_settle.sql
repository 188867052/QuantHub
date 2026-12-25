IF OBJECT_ID(N'[dbo].[fut_settle]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[fut_settle] (
        [RowKey] nvarchar(450) NOT NULL,
        [StockCode] nvarchar(450) NULL,
        [DataDate] nvarchar(450) NULL,
        [settle] float NULL,
        [trading_fee_rate] float NULL,
        [trading_fee] float NULL,
        [delivery_fee] float NULL,
        [b_hedging_margin_rate] float NULL,
        [s_hedging_margin_rate] float NULL,
        [long_margin_rate] float NULL,
        [short_margin_rate] float NULL,
        [offset_today_fee] float NULL,
        [exchange] nvarchar(max) NULL,
        [fee_unit] nvarchar(max) NULL,
        [fee_type] nvarchar(max) NULL,
        [PayloadJson] nvarchar(max) NOT NULL DEFAULT N'{}',
        [SyncedAtUtc] nvarchar(max) NOT NULL,
        CONSTRAINT [PK_fut_settle] PRIMARY KEY ([RowKey])
    );
END;

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[fut_settle]', N'U') AND [name] = N'IX_fut_settle_StockCode')
CREATE INDEX [IX_fut_settle_StockCode] ON [dbo].[fut_settle] ([StockCode]);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[fut_settle]', N'U') AND [name] = N'IX_fut_settle_DataDate')
CREATE INDEX [IX_fut_settle_DataDate] ON [dbo].[fut_settle] ([DataDate]);
