IF OBJECT_ID(N'[dbo].[cn_m]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[cn_m] (
        [RowKey] nvarchar(450) NOT NULL,
        [StockCode] nvarchar(450) NULL,
        [DataDate] nvarchar(450) NULL,
        [month] nvarchar(max) NULL,
        [m0] float NULL,
        [m0_yoy] float NULL,
        [m0_mom] float NULL,
        [m1] float NULL,
        [m1_yoy] float NULL,
        [m1_mom] float NULL,
        [m2] float NULL,
        [m2_yoy] float NULL,
        [m2_mom] float NULL,
        [PayloadJson] nvarchar(max) NOT NULL DEFAULT N'{}',
        [SyncedAtUtc] nvarchar(max) NOT NULL,
        CONSTRAINT [PK_cn_m] PRIMARY KEY ([RowKey])
    );
END;

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[cn_m]', N'U') AND [name] = N'IX_cn_m_StockCode')
CREATE INDEX [IX_cn_m_StockCode] ON [dbo].[cn_m] ([StockCode]);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[cn_m]', N'U') AND [name] = N'IX_cn_m_DataDate')
CREATE INDEX [IX_cn_m_DataDate] ON [dbo].[cn_m] ([DataDate]);
