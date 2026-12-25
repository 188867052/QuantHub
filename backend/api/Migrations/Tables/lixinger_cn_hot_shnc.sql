IF OBJECT_ID(N'[dbo].[lixinger_cn_hot_shnc]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[lixinger_cn_hot_shnc] (
        [RowKey] nvarchar(450) NOT NULL,
        [StockCode] nvarchar(450) NULL,
        [DataDate] nvarchar(450) NULL,
        [shnc_rld] nvarchar(max) NULL,
        [shnc_rln] bigint NULL,
        [shnc_d90] float NULL,
        [shnc_qld] nvarchar(max) NULL,
        [shnc_qln] bigint NULL,
        [shnc_q1] float NULL,
        [shnc_q2] float NULL,
        [shnc_q3] float NULL,
        [shnc_y1] float NULL,
        [shnc_y2] float NULL,
        [PayloadJson] nvarchar(max) NOT NULL DEFAULT N'{}',
        [SyncedAtUtc] nvarchar(max) NOT NULL,
        CONSTRAINT [PK_lixinger_cn_hot_shnc] PRIMARY KEY ([RowKey])
    );
END;

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[lixinger_cn_hot_shnc]', N'U') AND [name] = N'IX_lixinger_cn_hot_shnc_StockCode')
CREATE INDEX [IX_lixinger_cn_hot_shnc_StockCode] ON [dbo].[lixinger_cn_hot_shnc] ([StockCode]);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[lixinger_cn_hot_shnc]', N'U') AND [name] = N'IX_lixinger_cn_hot_shnc_DataDate')
CREATE INDEX [IX_lixinger_cn_hot_shnc_DataDate] ON [dbo].[lixinger_cn_hot_shnc] ([DataDate]);
