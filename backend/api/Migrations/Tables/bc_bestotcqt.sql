IF OBJECT_ID(N'[dbo].[bc_bestotcqt]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[bc_bestotcqt] (
        [RowKey] nvarchar(450) NOT NULL,
        [StockCode] nvarchar(450) NULL,
        [DataDate] nvarchar(450) NULL,
        [name] nvarchar(max) NULL,
        [remain_maturity] nvarchar(max) NULL,
        [bond_type] nvarchar(max) NULL,
        [best_buy_bank] nvarchar(max) NULL,
        [best_buy_yield] float NULL,
        [best_buy_price] float NULL,
        [best_sell_bank] nvarchar(max) NULL,
        [best_sell_yield] float NULL,
        [best_sell_price] float NULL,
        [PayloadJson] nvarchar(max) NOT NULL DEFAULT N'{}',
        [SyncedAtUtc] nvarchar(max) NOT NULL,
        CONSTRAINT [PK_bc_bestotcqt] PRIMARY KEY ([RowKey])
    );
END;

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[bc_bestotcqt]', N'U') AND [name] = N'IX_bc_bestotcqt_StockCode')
CREATE INDEX [IX_bc_bestotcqt_StockCode] ON [dbo].[bc_bestotcqt] ([StockCode]);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[bc_bestotcqt]', N'U') AND [name] = N'IX_bc_bestotcqt_DataDate')
CREATE INDEX [IX_bc_bestotcqt_DataDate] ON [dbo].[bc_bestotcqt] ([DataDate]);
