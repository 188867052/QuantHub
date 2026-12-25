IF OBJECT_ID(N'[dbo].[fut_adjfactor]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[fut_adjfactor] (
        [RowKey] nvarchar(450) NOT NULL,
        [StockCode] nvarchar(450) NULL,
        [DataDate] nvarchar(450) NULL,
        [exchange] nvarchar(max) NULL,
        [adj_factor] float NULL,
        [PayloadJson] nvarchar(max) NOT NULL DEFAULT N'{}',
        [SyncedAtUtc] nvarchar(max) NOT NULL,
        CONSTRAINT [PK_fut_adjfactor] PRIMARY KEY ([RowKey])
    );
END;

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[fut_adjfactor]', N'U') AND [name] = N'IX_fut_adjfactor_StockCode')
CREATE INDEX [IX_fut_adjfactor_StockCode] ON [dbo].[fut_adjfactor] ([StockCode]);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[fut_adjfactor]', N'U') AND [name] = N'IX_fut_adjfactor_DataDate')
CREATE INDEX [IX_fut_adjfactor_DataDate] ON [dbo].[fut_adjfactor] ([DataDate]);
