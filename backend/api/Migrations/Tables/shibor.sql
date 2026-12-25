IF OBJECT_ID(N'[dbo].[shibor]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[shibor] (
        [RowKey] nvarchar(450) NOT NULL,
        [StockCode] nvarchar(450) NULL,
        [DataDate] nvarchar(450) NULL,
        [on] float NULL,
        [PayloadJson] nvarchar(max) NOT NULL DEFAULT N'{}',
        [SyncedAtUtc] nvarchar(max) NOT NULL,
        CONSTRAINT [PK_shibor] PRIMARY KEY ([RowKey])
    );
END;

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[shibor]', N'U') AND [name] = N'IX_shibor_StockCode')
CREATE INDEX [IX_shibor_StockCode] ON [dbo].[shibor] ([StockCode]);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[shibor]', N'U') AND [name] = N'IX_shibor_DataDate')
CREATE INDEX [IX_shibor_DataDate] ON [dbo].[shibor] ([DataDate]);
