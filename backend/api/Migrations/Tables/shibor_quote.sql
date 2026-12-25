IF OBJECT_ID(N'[dbo].[shibor_quote]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[shibor_quote] (
        [RowKey] nvarchar(450) NOT NULL,
        [StockCode] nvarchar(450) NULL,
        [DataDate] nvarchar(450) NULL,
        [bank] nvarchar(max) NULL,
        [on_b] float NULL,
        [on_a] float NULL,
        [PayloadJson] nvarchar(max) NOT NULL DEFAULT N'{}',
        [SyncedAtUtc] nvarchar(max) NOT NULL,
        CONSTRAINT [PK_shibor_quote] PRIMARY KEY ([RowKey])
    );
END;

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[shibor_quote]', N'U') AND [name] = N'IX_shibor_quote_StockCode')
CREATE INDEX [IX_shibor_quote_StockCode] ON [dbo].[shibor_quote] ([StockCode]);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[shibor_quote]', N'U') AND [name] = N'IX_shibor_quote_DataDate')
CREATE INDEX [IX_shibor_quote_DataDate] ON [dbo].[shibor_quote] ([DataDate]);
