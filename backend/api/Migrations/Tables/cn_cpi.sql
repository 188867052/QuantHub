IF OBJECT_ID(N'[dbo].[cn_cpi]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[cn_cpi] (
        [RowKey] nvarchar(450) NOT NULL,
        [StockCode] nvarchar(450) NULL,
        [DataDate] nvarchar(450) NULL,
        [month] nvarchar(max) NULL,
        [nt_val] float NULL,
        [nt_yoy] float NULL,
        [nt_mom] float NULL,
        [nt_accu] float NULL,
        [town_val] float NULL,
        [town_yoy] float NULL,
        [town_mom] float NULL,
        [town_accu] float NULL,
        [cnt_val] float NULL,
        [cnt_yoy] float NULL,
        [cnt_mom] float NULL,
        [cnt_accu] float NULL,
        [PayloadJson] nvarchar(max) NOT NULL DEFAULT N'{}',
        [SyncedAtUtc] nvarchar(max) NOT NULL,
        CONSTRAINT [PK_cn_cpi] PRIMARY KEY ([RowKey])
    );
END;

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[cn_cpi]', N'U') AND [name] = N'IX_cn_cpi_StockCode')
CREATE INDEX [IX_cn_cpi_StockCode] ON [dbo].[cn_cpi] ([StockCode]);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[cn_cpi]', N'U') AND [name] = N'IX_cn_cpi_DataDate')
CREATE INDEX [IX_cn_cpi_DataDate] ON [dbo].[cn_cpi] ([DataDate]);
