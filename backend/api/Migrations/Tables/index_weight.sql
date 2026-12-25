IF OBJECT_ID(N'[dbo].[index_weight]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[index_weight] (
        [RowKey] nvarchar(450) NOT NULL,
        [StockCode] nvarchar(450) NULL,
        [DataDate] nvarchar(450) NULL,
        [index_code] nvarchar(max) NULL,
        [con_code] nvarchar(max) NULL,
        [weight] float NULL,
        [PayloadJson] nvarchar(max) NOT NULL DEFAULT N'{}',
        [SyncedAtUtc] nvarchar(max) NOT NULL,
        CONSTRAINT [PK_index_weight] PRIMARY KEY ([RowKey])
    );
END;

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[index_weight]', N'U') AND [name] = N'IX_index_weight_StockCode')
CREATE INDEX [IX_index_weight_StockCode] ON [dbo].[index_weight] ([StockCode]);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[index_weight]', N'U') AND [name] = N'IX_index_weight_DataDate')
CREATE INDEX [IX_index_weight_DataDate] ON [dbo].[index_weight] ([DataDate]);
