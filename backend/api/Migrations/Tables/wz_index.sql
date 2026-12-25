IF OBJECT_ID(N'[dbo].[wz_index]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[wz_index] (
        [RowKey] nvarchar(450) NOT NULL,
        [StockCode] nvarchar(450) NULL,
        [DataDate] nvarchar(450) NULL,
        [comp_rate] float NULL,
        [center_rate] float NULL,
        [micro_rate] float NULL,
        [cm_rate] float NULL,
        [sdb_rate] float NULL,
        [om_rate] float NULL,
        [aa_rate] float NULL,
        [m1_rate] float NULL,
        [m3_rate] float NULL,
        [m6_rate] float NULL,
        [m12_rate] float NULL,
        [long_rate] float NULL,
        [PayloadJson] nvarchar(max) NOT NULL DEFAULT N'{}',
        [SyncedAtUtc] nvarchar(max) NOT NULL,
        CONSTRAINT [PK_wz_index] PRIMARY KEY ([RowKey])
    );
END;

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[wz_index]', N'U') AND [name] = N'IX_wz_index_StockCode')
CREATE INDEX [IX_wz_index_StockCode] ON [dbo].[wz_index] ([StockCode]);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[wz_index]', N'U') AND [name] = N'IX_wz_index_DataDate')
CREATE INDEX [IX_wz_index_DataDate] ON [dbo].[wz_index] ([DataDate]);
