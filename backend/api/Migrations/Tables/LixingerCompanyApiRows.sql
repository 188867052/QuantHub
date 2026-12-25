IF OBJECT_ID(N'[dbo].[LixingerCompanyApiRows]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[LixingerCompanyApiRows] (
        [ApiKey] nvarchar(64) NOT NULL,
        [RowKey] nvarchar(128) NOT NULL,
        [StockCode] nvarchar(24) NULL,
        [DataDate] nvarchar(32) NULL,
        [PayloadJson] nvarchar(max) NOT NULL DEFAULT N'{}',
        [SyncedAtUtc] datetime2 NOT NULL,
        CONSTRAINT [PK_LixingerCompanyApiRows] PRIMARY KEY ([ApiKey], [RowKey])
    );
END;

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[LixingerCompanyApiRows]', N'U') AND [name] = N'IX_LixingerCompanyApiRows_ApiKey_StockCode')
CREATE INDEX [IX_LixingerCompanyApiRows_ApiKey_StockCode] ON [dbo].[LixingerCompanyApiRows] ([ApiKey], [StockCode]);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[LixingerCompanyApiRows]', N'U') AND [name] = N'IX_LixingerCompanyApiRows_ApiKey_DataDate')
CREATE INDEX [IX_LixingerCompanyApiRows_ApiKey_DataDate] ON [dbo].[LixingerCompanyApiRows] ([ApiKey], [DataDate]);
