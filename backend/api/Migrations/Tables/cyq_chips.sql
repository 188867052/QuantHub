IF OBJECT_ID(N'[dbo].[cyq_chips]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[cyq_chips] (
        [RowKey] nvarchar(450) NOT NULL,
        [StockCode] nvarchar(450) NULL,
        [DataDate] nvarchar(450) NULL,
        [price] float NULL,
        [percent] float NULL,
        [PayloadJson] nvarchar(max) NOT NULL DEFAULT N'{}',
        [SyncedAtUtc] nvarchar(max) NOT NULL,
        CONSTRAINT [PK_cyq_chips] PRIMARY KEY ([RowKey])
    );
END;

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[cyq_chips]', N'U') AND [name] = N'IX_cyq_chips_StockCode')
CREATE INDEX [IX_cyq_chips_StockCode] ON [dbo].[cyq_chips] ([StockCode]);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[cyq_chips]', N'U') AND [name] = N'IX_cyq_chips_DataDate')
CREATE INDEX [IX_cyq_chips_DataDate] ON [dbo].[cyq_chips] ([DataDate]);
