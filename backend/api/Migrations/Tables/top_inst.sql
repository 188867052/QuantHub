IF OBJECT_ID(N'[dbo].[top_inst]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[top_inst] (
        [RowKey] nvarchar(450) NOT NULL,
        [StockCode] nvarchar(450) NULL,
        [DataDate] nvarchar(450) NULL,
        [exalter] nvarchar(max) NULL,
        [side] nvarchar(max) NULL,
        [buy] float NULL,
        [buy_rate] float NULL,
        [sell] float NULL,
        [sell_rate] float NULL,
        [net_buy] float NULL,
        [reason] nvarchar(max) NULL,
        [PayloadJson] nvarchar(max) NOT NULL DEFAULT N'{}',
        [SyncedAtUtc] nvarchar(max) NOT NULL,
        CONSTRAINT [PK_top_inst] PRIMARY KEY ([RowKey])
    );
END;

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[top_inst]', N'U') AND [name] = N'IX_top_inst_StockCode')
CREATE INDEX [IX_top_inst_StockCode] ON [dbo].[top_inst] ([StockCode]);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[top_inst]', N'U') AND [name] = N'IX_top_inst_DataDate')
CREATE INDEX [IX_top_inst_DataDate] ON [dbo].[top_inst] ([DataDate]);
