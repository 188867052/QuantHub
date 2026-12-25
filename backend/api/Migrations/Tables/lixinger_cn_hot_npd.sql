IF OBJECT_ID(N'[dbo].[lixinger_cn_hot_npd]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[lixinger_cn_hot_npd] (
        [RowKey] nvarchar(450) NOT NULL,
        [StockCode] nvarchar(450) NULL,
        [DataDate] nvarchar(450) NULL,
        [tpr_fl] float NULL,
        [tnp_fl] bigint NULL,
        [tda_fl] bigint NULL,
        [last_data_date] nvarchar(max) NULL,
        [PayloadJson] nvarchar(max) NOT NULL DEFAULT N'{}',
        [SyncedAtUtc] nvarchar(max) NOT NULL,
        CONSTRAINT [PK_lixinger_cn_hot_npd] PRIMARY KEY ([RowKey])
    );
END;

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[lixinger_cn_hot_npd]', N'U') AND [name] = N'IX_lixinger_cn_hot_npd_StockCode')
CREATE INDEX [IX_lixinger_cn_hot_npd_StockCode] ON [dbo].[lixinger_cn_hot_npd] ([StockCode]);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[lixinger_cn_hot_npd]', N'U') AND [name] = N'IX_lixinger_cn_hot_npd_DataDate')
CREATE INDEX [IX_lixinger_cn_hot_npd_DataDate] ON [dbo].[lixinger_cn_hot_npd] ([DataDate]);
