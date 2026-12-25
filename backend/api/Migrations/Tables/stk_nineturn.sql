IF OBJECT_ID(N'[dbo].[stk_nineturn]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[stk_nineturn] (
        [RowKey] nvarchar(450) NOT NULL,
        [StockCode] nvarchar(450) NULL,
        [DataDate] nvarchar(450) NULL,
        [freq] nvarchar(max) NULL,
        [open] float NULL,
        [high] float NULL,
        [low] float NULL,
        [close] float NULL,
        [vol] float NULL,
        [amount] float NULL,
        [up_count] float NULL,
        [down_count] float NULL,
        [nine_up_turn] nvarchar(max) NULL,
        [nine_down_turn] nvarchar(max) NULL,
        [PayloadJson] nvarchar(max) NOT NULL DEFAULT N'{}',
        [SyncedAtUtc] nvarchar(max) NOT NULL,
        CONSTRAINT [PK_stk_nineturn] PRIMARY KEY ([RowKey])
    );
END;

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[stk_nineturn]', N'U') AND [name] = N'IX_stk_nineturn_StockCode')
CREATE INDEX [IX_stk_nineturn_StockCode] ON [dbo].[stk_nineturn] ([StockCode]);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[stk_nineturn]', N'U') AND [name] = N'IX_stk_nineturn_DataDate')
CREATE INDEX [IX_stk_nineturn_DataDate] ON [dbo].[stk_nineturn] ([DataDate]);
