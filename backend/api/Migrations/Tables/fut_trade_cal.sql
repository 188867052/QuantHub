IF OBJECT_ID(N'[dbo].[fut_trade_cal]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[fut_trade_cal] (
        [RowKey] nvarchar(450) NOT NULL,
        [StockCode] nvarchar(450) NULL,
        [DataDate] nvarchar(450) NULL,
        [exchange] nvarchar(max) NULL,
        [cal_date] nvarchar(max) NULL,
        [is_open] bigint NULL,
        [pretrade_date] nvarchar(max) NULL,
        [PayloadJson] nvarchar(max) NOT NULL DEFAULT N'{}',
        [SyncedAtUtc] nvarchar(max) NOT NULL,
        CONSTRAINT [PK_fut_trade_cal] PRIMARY KEY ([RowKey])
    );
END;

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[fut_trade_cal]', N'U') AND [name] = N'IX_fut_trade_cal_StockCode')
CREATE INDEX [IX_fut_trade_cal_StockCode] ON [dbo].[fut_trade_cal] ([StockCode]);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[fut_trade_cal]', N'U') AND [name] = N'IX_fut_trade_cal_DataDate')
CREATE INDEX [IX_fut_trade_cal_DataDate] ON [dbo].[fut_trade_cal] ([DataDate]);
