IF OBJECT_ID(N'[dbo].[bond_blk]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[bond_blk] (
        [RowKey] nvarchar(450) NOT NULL,
        [StockCode] nvarchar(450) NULL,
        [DataDate] nvarchar(450) NULL,
        [name] nvarchar(max) NULL,
        [price] float NULL,
        [vol] float NULL,
        [amount] float NULL,
        [PayloadJson] nvarchar(max) NOT NULL DEFAULT N'{}',
        [SyncedAtUtc] nvarchar(max) NOT NULL,
        CONSTRAINT [PK_bond_blk] PRIMARY KEY ([RowKey])
    );
END;

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[bond_blk]', N'U') AND [name] = N'IX_bond_blk_StockCode')
CREATE INDEX [IX_bond_blk_StockCode] ON [dbo].[bond_blk] ([StockCode]);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[bond_blk]', N'U') AND [name] = N'IX_bond_blk_DataDate')
CREATE INDEX [IX_bond_blk_DataDate] ON [dbo].[bond_blk] ([DataDate]);
