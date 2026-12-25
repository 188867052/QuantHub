IF OBJECT_ID(N'[dbo].[lixinger_cn_hot_mssc]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[lixinger_cn_hot_mssc] (
        [RowKey] nvarchar(450) NOT NULL,
        [StockCode] nvarchar(450) NULL,
        [DataDate] nvarchar(450) NULL,
        [last_data_date] nvarchar(max) NULL,
        [mssca_last] float NULL,
        [mssc_cap_rc_last] float NULL,
        [mssca_y1] float NULL,
        [mssca_y2] float NULL,
        [mssca_y3] float NULL,
        [mssc_cap_rc_y1] float NULL,
        [mssc_cap_rc_y2] float NULL,
        [mssc_cap_rc_y3] float NULL,
        [mssc_cap_rc_m6] float NULL,
        [mssca_m6] float NULL,
        [PayloadJson] nvarchar(max) NOT NULL DEFAULT N'{}',
        [SyncedAtUtc] nvarchar(max) NOT NULL,
        CONSTRAINT [PK_lixinger_cn_hot_mssc] PRIMARY KEY ([RowKey])
    );
END;

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[lixinger_cn_hot_mssc]', N'U') AND [name] = N'IX_lixinger_cn_hot_mssc_StockCode')
CREATE INDEX [IX_lixinger_cn_hot_mssc_StockCode] ON [dbo].[lixinger_cn_hot_mssc] ([StockCode]);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[lixinger_cn_hot_mssc]', N'U') AND [name] = N'IX_lixinger_cn_hot_mssc_DataDate')
CREATE INDEX [IX_lixinger_cn_hot_mssc_DataDate] ON [dbo].[lixinger_cn_hot_mssc] ([DataDate]);
