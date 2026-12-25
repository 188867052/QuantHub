IF OBJECT_ID(N'[dbo].[repurchase]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[repurchase] (
        [RowKey] nvarchar(450) NOT NULL,
        [StockCode] nvarchar(450) NULL,
        [DataDate] nvarchar(450) NULL,
        [ann_date] nvarchar(max) NULL,
        [end_date] nvarchar(max) NULL,
        [proc] nvarchar(max) NULL,
        [exp_date] nvarchar(max) NULL,
        [vol] float NULL,
        [amount] float NULL,
        [high_limit] float NULL,
        [low_limit] float NULL,
        [PayloadJson] nvarchar(max) NOT NULL DEFAULT N'{}',
        [SyncedAtUtc] nvarchar(max) NOT NULL,
        CONSTRAINT [PK_repurchase] PRIMARY KEY ([RowKey])
    );
END;

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[repurchase]', N'U') AND [name] = N'IX_repurchase_StockCode')
CREATE INDEX [IX_repurchase_StockCode] ON [dbo].[repurchase] ([StockCode]);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[repurchase]', N'U') AND [name] = N'IX_repurchase_DataDate')
CREATE INDEX [IX_repurchase_DataDate] ON [dbo].[repurchase] ([DataDate]);
