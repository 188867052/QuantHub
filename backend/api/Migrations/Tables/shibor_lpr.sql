IF OBJECT_ID(N'[dbo].[shibor_lpr]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[shibor_lpr] (
        [RowKey] nvarchar(450) NOT NULL,
        [StockCode] nvarchar(450) NULL,
        [DataDate] nvarchar(450) NULL,
        [PayloadJson] nvarchar(max) NOT NULL DEFAULT N'{}',
        [SyncedAtUtc] nvarchar(max) NOT NULL,
        CONSTRAINT [PK_shibor_lpr] PRIMARY KEY ([RowKey])
    );
END;

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[shibor_lpr]', N'U') AND [name] = N'IX_shibor_lpr_StockCode')
CREATE INDEX [IX_shibor_lpr_StockCode] ON [dbo].[shibor_lpr] ([StockCode]);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[shibor_lpr]', N'U') AND [name] = N'IX_shibor_lpr_DataDate')
CREATE INDEX [IX_shibor_lpr_DataDate] ON [dbo].[shibor_lpr] ([DataDate]);
