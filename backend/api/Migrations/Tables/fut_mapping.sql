IF OBJECT_ID(N'[dbo].[fut_mapping]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[fut_mapping] (
        [RowKey] nvarchar(450) NOT NULL,
        [StockCode] nvarchar(450) NULL,
        [DataDate] nvarchar(450) NULL,
        [mapping_ts_code] nvarchar(max) NULL,
        [PayloadJson] nvarchar(max) NOT NULL DEFAULT N'{}',
        [SyncedAtUtc] nvarchar(max) NOT NULL,
        CONSTRAINT [PK_fut_mapping] PRIMARY KEY ([RowKey])
    );
END;

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[fut_mapping]', N'U') AND [name] = N'IX_fut_mapping_StockCode')
CREATE INDEX [IX_fut_mapping_StockCode] ON [dbo].[fut_mapping] ([StockCode]);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[fut_mapping]', N'U') AND [name] = N'IX_fut_mapping_DataDate')
CREATE INDEX [IX_fut_mapping_DataDate] ON [dbo].[fut_mapping] ([DataDate]);
