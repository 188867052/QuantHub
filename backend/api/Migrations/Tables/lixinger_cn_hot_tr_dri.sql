IF OBJECT_ID(N'[dbo].[lixinger_cn_hot_tr_dri]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[lixinger_cn_hot_tr_dri] (
        [RowKey] nvarchar(450) NOT NULL,
        [StockCode] nvarchar(450) NULL,
        [DataDate] nvarchar(450) NULL,
        [cagr_p_r_fs] float NULL,
        [p_r_fs] float NULL,
        [last_data_date] nvarchar(max) NULL,
        [period_date] nvarchar(max) NULL,
        [cagr_p_r_y3] float NULL,
        [PayloadJson] nvarchar(max) NOT NULL DEFAULT N'{}',
        [SyncedAtUtc] nvarchar(max) NOT NULL,
        CONSTRAINT [PK_lixinger_cn_hot_tr_dri] PRIMARY KEY ([RowKey])
    );
END;

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[lixinger_cn_hot_tr_dri]', N'U') AND [name] = N'IX_lixinger_cn_hot_tr_dri_StockCode')
CREATE INDEX [IX_lixinger_cn_hot_tr_dri_StockCode] ON [dbo].[lixinger_cn_hot_tr_dri] ([StockCode]);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[lixinger_cn_hot_tr_dri]', N'U') AND [name] = N'IX_lixinger_cn_hot_tr_dri_DataDate')
CREATE INDEX [IX_lixinger_cn_hot_tr_dri_DataDate] ON [dbo].[lixinger_cn_hot_tr_dri] ([DataDate]);
