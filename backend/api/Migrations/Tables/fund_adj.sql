IF OBJECT_ID(N'[dbo].[fund_adj]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[fund_adj] (
        [RowKey] nvarchar(450) NOT NULL,
        [StockCode] nvarchar(450) NULL,
        [DataDate] nvarchar(450) NULL,
        [adj_factor] float NULL,
        [PayloadJson] nvarchar(max) NOT NULL DEFAULT N'{}',
        [SyncedAtUtc] nvarchar(max) NOT NULL,
        CONSTRAINT [PK_fund_adj] PRIMARY KEY ([RowKey])
    );
END;

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[fund_adj]', N'U') AND [name] = N'IX_fund_adj_StockCode')
CREATE INDEX [IX_fund_adj_StockCode] ON [dbo].[fund_adj] ([StockCode]);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[fund_adj]', N'U') AND [name] = N'IX_fund_adj_DataDate')
CREATE INDEX [IX_fund_adj_DataDate] ON [dbo].[fund_adj] ([DataDate]);
