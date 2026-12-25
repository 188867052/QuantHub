IF OBJECT_ID(N'[dbo].[libor]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[libor] (
        [RowKey] nvarchar(450) NOT NULL,
        [StockCode] nvarchar(450) NULL,
        [DataDate] nvarchar(450) NULL,
        [curr_type] nvarchar(max) NULL,
        [on] float NULL,
        [PayloadJson] nvarchar(max) NOT NULL DEFAULT N'{}',
        [SyncedAtUtc] nvarchar(max) NOT NULL,
        CONSTRAINT [PK_libor] PRIMARY KEY ([RowKey])
    );
END;

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[libor]', N'U') AND [name] = N'IX_libor_StockCode')
CREATE INDEX [IX_libor_StockCode] ON [dbo].[libor] ([StockCode]);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[libor]', N'U') AND [name] = N'IX_libor_DataDate')
CREATE INDEX [IX_libor_DataDate] ON [dbo].[libor] ([DataDate]);
