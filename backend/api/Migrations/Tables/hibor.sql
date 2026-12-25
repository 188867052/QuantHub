IF OBJECT_ID(N'[dbo].[hibor]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[hibor] (
        [RowKey] nvarchar(450) NOT NULL,
        [StockCode] nvarchar(450) NULL,
        [DataDate] nvarchar(450) NULL,
        [on] float NULL,
        [PayloadJson] nvarchar(max) NOT NULL DEFAULT N'{}',
        [SyncedAtUtc] nvarchar(max) NOT NULL,
        CONSTRAINT [PK_hibor] PRIMARY KEY ([RowKey])
    );
END;

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[hibor]', N'U') AND [name] = N'IX_hibor_StockCode')
CREATE INDEX [IX_hibor_StockCode] ON [dbo].[hibor] ([StockCode]);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[hibor]', N'U') AND [name] = N'IX_hibor_DataDate')
CREATE INDEX [IX_hibor_DataDate] ON [dbo].[hibor] ([DataDate]);
