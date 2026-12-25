IF OBJECT_ID(N'[dbo].[sw_mins]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[sw_mins] (
        [RowKey] nvarchar(450) NOT NULL,
        [StockCode] nvarchar(450) NULL,
        [DataDate] nvarchar(450) NULL,
        [trade_time] nvarchar(max) NULL,
        [open] float NULL,
        [close] float NULL,
        [high] float NULL,
        [low] float NULL,
        [amount] float NULL,
        [vol] float NULL,
        [PayloadJson] nvarchar(max) NOT NULL DEFAULT N'{}',
        [SyncedAtUtc] nvarchar(max) NOT NULL,
        CONSTRAINT [PK_sw_mins] PRIMARY KEY ([RowKey])
    );
END;

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[sw_mins]', N'U') AND [name] = N'IX_sw_mins_StockCode')
CREATE INDEX [IX_sw_mins_StockCode] ON [dbo].[sw_mins] ([StockCode]);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[sw_mins]', N'U') AND [name] = N'IX_sw_mins_DataDate')
CREATE INDEX [IX_sw_mins_DataDate] ON [dbo].[sw_mins] ([DataDate]);
