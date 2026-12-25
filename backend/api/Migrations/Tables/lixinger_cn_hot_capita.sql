IF OBJECT_ID(N'[dbo].[lixinger_cn_hot_capita]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[lixinger_cn_hot_capita] (
        [RowKey] nvarchar(450) NOT NULL,
        [StockCode] nvarchar(450) NULL,
        [DataDate] nvarchar(450) NULL,
        [last_data_date] nvarchar(max) NULL,
        [stn] bigint NULL,
        [stn_mc_pc] bigint NULL,
        [stn_toi_pc] float NULL,
        [stn_np_pc] float NULL,
        [stn_ncffoa_pc] bigint NULL,
        [stn_s_pc] float NULL,
        [PayloadJson] nvarchar(max) NOT NULL DEFAULT N'{}',
        [SyncedAtUtc] nvarchar(max) NOT NULL,
        CONSTRAINT [PK_lixinger_cn_hot_capita] PRIMARY KEY ([RowKey])
    );
END;

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[lixinger_cn_hot_capita]', N'U') AND [name] = N'IX_lixinger_cn_hot_capita_StockCode')
CREATE INDEX [IX_lixinger_cn_hot_capita_StockCode] ON [dbo].[lixinger_cn_hot_capita] ([StockCode]);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[lixinger_cn_hot_capita]', N'U') AND [name] = N'IX_lixinger_cn_hot_capita_DataDate')
CREATE INDEX [IX_lixinger_cn_hot_capita_DataDate] ON [dbo].[lixinger_cn_hot_capita] ([DataDate]);
