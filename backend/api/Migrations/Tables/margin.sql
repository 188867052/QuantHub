IF OBJECT_ID(N'[dbo].[margin]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[margin] (
        [RowKey] nvarchar(450) NOT NULL,
        [StockCode] nvarchar(450) NULL,
        [DataDate] nvarchar(450) NULL,
        [exchange_id] nvarchar(max) NULL,
        [rzye] float NULL,
        [rzmre] float NULL,
        [rzche] float NULL,
        [rqye] float NULL,
        [rqmcl] float NULL,
        [rzrqye] float NULL,
        [rqyl] float NULL,
        [PayloadJson] nvarchar(max) NOT NULL DEFAULT N'{}',
        [SyncedAtUtc] nvarchar(max) NOT NULL,
        CONSTRAINT [PK_margin] PRIMARY KEY ([RowKey])
    );
END;

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[margin]', N'U') AND [name] = N'IX_margin_StockCode')
CREATE INDEX [IX_margin_StockCode] ON [dbo].[margin] ([StockCode]);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[margin]', N'U') AND [name] = N'IX_margin_DataDate')
CREATE INDEX [IX_margin_DataDate] ON [dbo].[margin] ([DataDate]);
