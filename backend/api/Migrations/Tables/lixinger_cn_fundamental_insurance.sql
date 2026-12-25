IF OBJECT_ID(N'[dbo].[lixinger_cn_fundamental_insurance]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[lixinger_cn_fundamental_insurance] (
        [RowKey] nvarchar(450) NOT NULL,
        [StockCode] nvarchar(450) NULL,
        [DataDate] nvarchar(450) NULL,
        [date] nvarchar(max) NULL,
        [pe_ttm] float NULL,
        [ps_ttm] float NULL,
        [pcf_ttm] float NULL,
        [PayloadJson] nvarchar(max) NOT NULL DEFAULT N'{}',
        [SyncedAtUtc] nvarchar(max) NOT NULL,
        CONSTRAINT [PK_lixinger_cn_fundamental_insurance] PRIMARY KEY ([RowKey])
    );
END;

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[lixinger_cn_fundamental_insurance]', N'U') AND [name] = N'IX_lixinger_cn_fundamental_insurance_StockCode')
CREATE INDEX [IX_lixinger_cn_fundamental_insurance_StockCode] ON [dbo].[lixinger_cn_fundamental_insurance] ([StockCode]);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[lixinger_cn_fundamental_insurance]', N'U') AND [name] = N'IX_lixinger_cn_fundamental_insurance_DataDate')
CREATE INDEX [IX_lixinger_cn_fundamental_insurance_DataDate] ON [dbo].[lixinger_cn_fundamental_insurance] ([DataDate]);
