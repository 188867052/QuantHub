IF OBJECT_ID(N'[dbo].[fund_share]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[fund_share] (
        [RowKey] nvarchar(450) NOT NULL,
        [StockCode] nvarchar(450) NULL,
        [DataDate] nvarchar(450) NULL,
        [fd_share] float NULL,
        [PayloadJson] nvarchar(max) NOT NULL DEFAULT N'{}',
        [SyncedAtUtc] nvarchar(max) NOT NULL,
        CONSTRAINT [PK_fund_share] PRIMARY KEY ([RowKey])
    );
END;

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[fund_share]', N'U') AND [name] = N'IX_fund_share_StockCode')
CREATE INDEX [IX_fund_share_StockCode] ON [dbo].[fund_share] ([StockCode]);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[fund_share]', N'U') AND [name] = N'IX_fund_share_DataDate')
CREATE INDEX [IX_fund_share_DataDate] ON [dbo].[fund_share] ([DataDate]);
