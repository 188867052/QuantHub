IF OBJECT_ID(N'[dbo].[top_list]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[top_list] (
        [RowKey] nvarchar(450) NOT NULL,
        [StockCode] nvarchar(450) NULL,
        [DataDate] nvarchar(450) NULL,
        [name] nvarchar(max) NULL,
        [close] float NULL,
        [pct_change] float NULL,
        [turnover_rate] float NULL,
        [amount] float NULL,
        [l_sell] float NULL,
        [l_buy] float NULL,
        [l_amount] float NULL,
        [net_amount] float NULL,
        [net_rate] float NULL,
        [amount_rate] float NULL,
        [float_values] float NULL,
        [reason] nvarchar(max) NULL,
        [PayloadJson] nvarchar(max) NOT NULL DEFAULT N'{}',
        [SyncedAtUtc] nvarchar(max) NOT NULL,
        CONSTRAINT [PK_top_list] PRIMARY KEY ([RowKey])
    );
END;

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[top_list]', N'U') AND [name] = N'IX_top_list_StockCode')
CREATE INDEX [IX_top_list_StockCode] ON [dbo].[top_list] ([StockCode]);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[top_list]', N'U') AND [name] = N'IX_top_list_DataDate')
CREATE INDEX [IX_top_list_DataDate] ON [dbo].[top_list] ([DataDate]);
