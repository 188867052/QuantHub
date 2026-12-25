IF OBJECT_ID(N'[dbo].[adj_factor]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[adj_factor] (
        [RowKey] nvarchar(450) NOT NULL,
        [StockCode] nvarchar(450) NULL,
        [DataDate] nvarchar(450) NULL,
        [adj_factor] float NULL,
        [PayloadJson] nvarchar(max) NOT NULL DEFAULT N'{}',
        [SyncedAtUtc] nvarchar(max) NOT NULL,
        CONSTRAINT [PK_adj_factor] PRIMARY KEY ([RowKey])
    );
END;

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[adj_factor]', N'U') AND [name] = N'IX_adj_factor_StockCode')
CREATE INDEX [IX_adj_factor_StockCode] ON [dbo].[adj_factor] ([StockCode]);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[adj_factor]', N'U') AND [name] = N'IX_adj_factor_DataDate')
CREATE INDEX [IX_adj_factor_DataDate] ON [dbo].[adj_factor] ([DataDate]);
