IF OBJECT_ID(N'[dbo].[lixinger_cn_hot_t_a]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[lixinger_cn_hot_t_a] (
        [RowKey] nvarchar(450) NOT NULL,
        [StockCode] nvarchar(450) NULL,
        [DataDate] nvarchar(450) NULL,
        [last_data_date] nvarchar(max) NULL,
        [tatnpa_last] float NULL,
        [tainpa_last] bigint NULL,
        [tatnpa_y1] float NULL,
        [PayloadJson] nvarchar(max) NOT NULL DEFAULT N'{}',
        [SyncedAtUtc] nvarchar(max) NOT NULL,
        CONSTRAINT [PK_lixinger_cn_hot_t_a] PRIMARY KEY ([RowKey])
    );
END;

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[lixinger_cn_hot_t_a]', N'U') AND [name] = N'IX_lixinger_cn_hot_t_a_StockCode')
CREATE INDEX [IX_lixinger_cn_hot_t_a_StockCode] ON [dbo].[lixinger_cn_hot_t_a] ([StockCode]);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[lixinger_cn_hot_t_a]', N'U') AND [name] = N'IX_lixinger_cn_hot_t_a_DataDate')
CREATE INDEX [IX_lixinger_cn_hot_t_a_DataDate] ON [dbo].[lixinger_cn_hot_t_a] ([DataDate]);
