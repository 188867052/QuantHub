IF OBJECT_ID(N'[dbo].[ft_mins]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[ft_mins] (
        [RowKey] nvarchar(450) NOT NULL,
        [StockCode] nvarchar(450) NULL,
        [DataDate] nvarchar(450) NULL,
        [trade_time] nvarchar(max) NULL,
        [open] float NULL,
        [close] float NULL,
        [high] float NULL,
        [low] float NULL,
        [vol] bigint NULL,
        [amount] float NULL,
        [oi] float NULL,
        [PayloadJson] nvarchar(max) NOT NULL DEFAULT N'{}',
        [SyncedAtUtc] nvarchar(max) NOT NULL,
        CONSTRAINT [PK_ft_mins] PRIMARY KEY ([RowKey])
    );
END;

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[ft_mins]', N'U') AND [name] = N'IX_ft_mins_StockCode')
CREATE INDEX [IX_ft_mins_StockCode] ON [dbo].[ft_mins] ([StockCode]);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[ft_mins]', N'U') AND [name] = N'IX_ft_mins_DataDate')
CREATE INDEX [IX_ft_mins_DataDate] ON [dbo].[ft_mins] ([DataDate]);
