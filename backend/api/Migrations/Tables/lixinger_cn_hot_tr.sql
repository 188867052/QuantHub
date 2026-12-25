IF OBJECT_ID(N'[dbo].[lixinger_cn_hot_tr]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[lixinger_cn_hot_tr] (
        [RowKey] nvarchar(450) NOT NULL,
        [StockCode] nvarchar(450) NULL,
        [DataDate] nvarchar(450) NULL,
        [last_data_date] nvarchar(max) NULL,
        [spc] float NULL,
        [ta] bigint NULL,
        [tr_d1] float NULL,
        [tr_d5] float NULL,
        [tr_d10] float NULL,
        [tr_d20] float NULL,
        [tr_d60] float NULL,
        [tr_d120] float NULL,
        [tr_d240] float NULL,
        [PayloadJson] nvarchar(max) NOT NULL DEFAULT N'{}',
        [SyncedAtUtc] nvarchar(max) NOT NULL,
        CONSTRAINT [PK_lixinger_cn_hot_tr] PRIMARY KEY ([RowKey])
    );
END;

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[lixinger_cn_hot_tr]', N'U') AND [name] = N'IX_lixinger_cn_hot_tr_StockCode')
CREATE INDEX [IX_lixinger_cn_hot_tr_StockCode] ON [dbo].[lixinger_cn_hot_tr] ([StockCode]);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[lixinger_cn_hot_tr]', N'U') AND [name] = N'IX_lixinger_cn_hot_tr_DataDate')
CREATE INDEX [IX_lixinger_cn_hot_tr_DataDate] ON [dbo].[lixinger_cn_hot_tr] ([DataDate]);
