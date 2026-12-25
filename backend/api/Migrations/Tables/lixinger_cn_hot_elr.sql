IF OBJECT_ID(N'[dbo].[lixinger_cn_hot_elr]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[lixinger_cn_hot_elr] (
        [RowKey] nvarchar(450) NOT NULL,
        [StockCode] nvarchar(450) NULL,
        [DataDate] nvarchar(450) NULL,
        [elr_s_y1] bigint NULL,
        [elr_s_cap_r_y1] bigint NULL,
        [elr_mc_y1] bigint NULL,
        [PayloadJson] nvarchar(max) NOT NULL DEFAULT N'{}',
        [SyncedAtUtc] nvarchar(max) NOT NULL,
        CONSTRAINT [PK_lixinger_cn_hot_elr] PRIMARY KEY ([RowKey])
    );
END;

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[lixinger_cn_hot_elr]', N'U') AND [name] = N'IX_lixinger_cn_hot_elr_StockCode')
CREATE INDEX [IX_lixinger_cn_hot_elr_StockCode] ON [dbo].[lixinger_cn_hot_elr] ([StockCode]);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[lixinger_cn_hot_elr]', N'U') AND [name] = N'IX_lixinger_cn_hot_elr_DataDate')
CREATE INDEX [IX_lixinger_cn_hot_elr_DataDate] ON [dbo].[lixinger_cn_hot_elr] ([DataDate]);
