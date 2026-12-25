IF OBJECT_ID(N'[dbo].[lixinger_cn_hot_df]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[lixinger_cn_hot_df] (
        [RowKey] nvarchar(450) NOT NULL,
        [StockCode] nvarchar(450) NULL,
        [DataDate] nvarchar(450) NULL,
        [dfr_fs] float NULL,
        [da_fs] bigint NULL,
        [fa_fs] bigint NULL,
        [financingFlag] bigint NULL,
        [PayloadJson] nvarchar(max) NOT NULL DEFAULT N'{}',
        [SyncedAtUtc] nvarchar(max) NOT NULL,
        CONSTRAINT [PK_lixinger_cn_hot_df] PRIMARY KEY ([RowKey])
    );
END;

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[lixinger_cn_hot_df]', N'U') AND [name] = N'IX_lixinger_cn_hot_df_StockCode')
CREATE INDEX [IX_lixinger_cn_hot_df_StockCode] ON [dbo].[lixinger_cn_hot_df] ([StockCode]);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[lixinger_cn_hot_df]', N'U') AND [name] = N'IX_lixinger_cn_hot_df_DataDate')
CREATE INDEX [IX_lixinger_cn_hot_df_DataDate] ON [dbo].[lixinger_cn_hot_df] ([DataDate]);
