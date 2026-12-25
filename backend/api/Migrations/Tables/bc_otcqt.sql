IF OBJECT_ID(N'[dbo].[bc_otcqt]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[bc_otcqt] (
        [RowKey] nvarchar(450) NOT NULL,
        [StockCode] nvarchar(450) NULL,
        [DataDate] nvarchar(450) NULL,
        [qt_time] nvarchar(max) NULL,
        [bank] nvarchar(max) NULL,
        [name] nvarchar(max) NULL,
        [maturity] nvarchar(max) NULL,
        [remain_maturity] nvarchar(max) NULL,
        [bond_type] nvarchar(max) NULL,
        [coupon_rate] float NULL,
        [buy_price] float NULL,
        [sell_price] float NULL,
        [buy_yield] float NULL,
        [sell_yield] float NULL,
        [PayloadJson] nvarchar(max) NOT NULL DEFAULT N'{}',
        [SyncedAtUtc] nvarchar(max) NOT NULL,
        CONSTRAINT [PK_bc_otcqt] PRIMARY KEY ([RowKey])
    );
END;

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[bc_otcqt]', N'U') AND [name] = N'IX_bc_otcqt_StockCode')
CREATE INDEX [IX_bc_otcqt_StockCode] ON [dbo].[bc_otcqt] ([StockCode]);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[bc_otcqt]', N'U') AND [name] = N'IX_bc_otcqt_DataDate')
CREATE INDEX [IX_bc_otcqt_DataDate] ON [dbo].[bc_otcqt] ([DataDate]);
