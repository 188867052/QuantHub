IF OBJECT_ID(N'[dbo].[ths_index]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[ths_index] (
        [RowKey] nvarchar(450) NOT NULL,
        [StockCode] nvarchar(450) NULL,
        [DataDate] nvarchar(450) NULL,
        [name] nvarchar(max) NULL,
        [count] bigint NULL,
        [exchange] nvarchar(max) NULL,
        [list_date] nvarchar(max) NULL,
        [type] nvarchar(max) NULL,
        [PayloadJson] nvarchar(max) NOT NULL DEFAULT N'{}',
        [SyncedAtUtc] nvarchar(max) NOT NULL,
        CONSTRAINT [PK_ths_index] PRIMARY KEY ([RowKey])
    );
END;

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[ths_index]', N'U') AND [name] = N'IX_ths_index_StockCode')
CREATE INDEX [IX_ths_index_StockCode] ON [dbo].[ths_index] ([StockCode]);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[ths_index]', N'U') AND [name] = N'IX_ths_index_DataDate')
CREATE INDEX [IX_ths_index_DataDate] ON [dbo].[ths_index] ([DataDate]);
