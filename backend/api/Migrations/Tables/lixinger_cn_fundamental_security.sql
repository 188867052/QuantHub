IF OBJECT_ID(N'[dbo].[lixinger_cn_fundamental_security]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[lixinger_cn_fundamental_security] (
        [RowKey] nvarchar(450) NOT NULL,
        [StockCode] nvarchar(450) NULL,
        [DataDate] nvarchar(450) NULL,
        [date] nvarchar(max) NULL,
        [pe_ttm] float NULL,
        [ps_ttm] float NULL,
        [pcf_ttm] float NULL,
        [PayloadJson] nvarchar(max) NOT NULL DEFAULT N'{}',
        [SyncedAtUtc] nvarchar(max) NOT NULL,
        CONSTRAINT [PK_lixinger_cn_fundamental_security] PRIMARY KEY ([RowKey])
    );
END;

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[lixinger_cn_fundamental_security]', N'U') AND [name] = N'IX_lixinger_cn_fundamental_security_StockCode')
CREATE INDEX [IX_lixinger_cn_fundamental_security_StockCode] ON [dbo].[lixinger_cn_fundamental_security] ([StockCode]);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[lixinger_cn_fundamental_security]', N'U') AND [name] = N'IX_lixinger_cn_fundamental_security_DataDate')
CREATE INDEX [IX_lixinger_cn_fundamental_security_DataDate] ON [dbo].[lixinger_cn_fundamental_security] ([DataDate]);
