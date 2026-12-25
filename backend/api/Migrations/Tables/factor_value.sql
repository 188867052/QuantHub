IF OBJECT_ID(N'[dbo].[factor_value]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[factor_value] (
        [RowKey] nvarchar(450) NOT NULL,
        [StockCode] nvarchar(450) NULL,
        [DataDate] nvarchar(450) NULL,
        [factor_name] nvarchar(max) NULL,
        [factor_value] float NULL,
        [PayloadJson] nvarchar(max) NOT NULL DEFAULT N'{}',
        [SyncedAtUtc] nvarchar(max) NOT NULL,
        CONSTRAINT [PK_factor_value] PRIMARY KEY ([RowKey])
    );
END;

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[factor_value]', N'U') AND [name] = N'IX_factor_value_StockCode')
CREATE INDEX [IX_factor_value_StockCode] ON [dbo].[factor_value] ([StockCode]);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[factor_value]', N'U') AND [name] = N'IX_factor_value_DataDate')
CREATE INDEX [IX_factor_value_DataDate] ON [dbo].[factor_value] ([DataDate]);
