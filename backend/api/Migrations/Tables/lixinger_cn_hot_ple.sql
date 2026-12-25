IF OBJECT_ID(N'[dbo].[lixinger_cn_hot_ple]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[lixinger_cn_hot_ple] (
        [RowKey] nvarchar(450) NOT NULL,
        [StockCode] nvarchar(450) NULL,
        [DataDate] nvarchar(450) NULL,
        [ps_sc_r] bigint NULL,
        [pc] bigint NULL,
        [ps] bigint NULL,
        [ps_mc] bigint NULL,
        [ps_shbt10sh_r] bigint NULL,
        [PayloadJson] nvarchar(max) NOT NULL DEFAULT N'{}',
        [SyncedAtUtc] nvarchar(max) NOT NULL,
        CONSTRAINT [PK_lixinger_cn_hot_ple] PRIMARY KEY ([RowKey])
    );
END;

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[lixinger_cn_hot_ple]', N'U') AND [name] = N'IX_lixinger_cn_hot_ple_StockCode')
CREATE INDEX [IX_lixinger_cn_hot_ple_StockCode] ON [dbo].[lixinger_cn_hot_ple] ([StockCode]);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[lixinger_cn_hot_ple]', N'U') AND [name] = N'IX_lixinger_cn_hot_ple_DataDate')
CREATE INDEX [IX_lixinger_cn_hot_ple_DataDate] ON [dbo].[lixinger_cn_hot_ple] ([DataDate]);
