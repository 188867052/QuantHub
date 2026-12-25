IF OBJECT_ID(N'[dbo].[lixinger_cn_hot_esc]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[lixinger_cn_hot_esc] (
        [RowKey] nvarchar(450) NOT NULL,
        [StockCode] nvarchar(450) NULL,
        [DataDate] nvarchar(450) NULL,
        [escm_last] bigint NULL,
        [esc_cap_rc_last] bigint NULL,
        [escm_m1] bigint NULL,
        [escm_m3] bigint NULL,
        [escm_m6] bigint NULL,
        [escm_y1] bigint NULL,
        [escm_y2] bigint NULL,
        [escm_y3] bigint NULL,
        [esc_cap_rc_m1] bigint NULL,
        [esc_cap_rc_m3] bigint NULL,
        [esc_cap_rc_m6] bigint NULL,
        [esc_cap_rc_y1] bigint NULL,
        [esc_cap_rc_y2] bigint NULL,
        [esc_cap_rc_y3] bigint NULL,
        [PayloadJson] nvarchar(max) NOT NULL DEFAULT N'{}',
        [SyncedAtUtc] nvarchar(max) NOT NULL,
        CONSTRAINT [PK_lixinger_cn_hot_esc] PRIMARY KEY ([RowKey])
    );
END;

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[lixinger_cn_hot_esc]', N'U') AND [name] = N'IX_lixinger_cn_hot_esc_StockCode')
CREATE INDEX [IX_lixinger_cn_hot_esc_StockCode] ON [dbo].[lixinger_cn_hot_esc] ([StockCode]);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[lixinger_cn_hot_esc]', N'U') AND [name] = N'IX_lixinger_cn_hot_esc_DataDate')
CREATE INDEX [IX_lixinger_cn_hot_esc_DataDate] ON [dbo].[lixinger_cn_hot_esc] ([DataDate]);
