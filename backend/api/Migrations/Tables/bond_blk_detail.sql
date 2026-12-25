IF OBJECT_ID(N'[dbo].[bond_blk_detail]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[bond_blk_detail] (
        [RowKey] nvarchar(450) NOT NULL,
        [StockCode] nvarchar(450) NULL,
        [DataDate] nvarchar(450) NULL,
        [name] nvarchar(max) NULL,
        [price] float NULL,
        [vol] float NULL,
        [amount] float NULL,
        [buy_dp] nvarchar(max) NULL,
        [sell_dp] nvarchar(max) NULL,
        [PayloadJson] nvarchar(max) NOT NULL DEFAULT N'{}',
        [SyncedAtUtc] nvarchar(max) NOT NULL,
        CONSTRAINT [PK_bond_blk_detail] PRIMARY KEY ([RowKey])
    );
END;

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[bond_blk_detail]', N'U') AND [name] = N'IX_bond_blk_detail_StockCode')
CREATE INDEX [IX_bond_blk_detail_StockCode] ON [dbo].[bond_blk_detail] ([StockCode]);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[bond_blk_detail]', N'U') AND [name] = N'IX_bond_blk_detail_DataDate')
CREATE INDEX [IX_bond_blk_detail_DataDate] ON [dbo].[bond_blk_detail] ([DataDate]);
