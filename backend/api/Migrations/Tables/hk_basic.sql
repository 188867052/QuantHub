IF OBJECT_ID(N'[dbo].[hk_basic]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[hk_basic] (
        [RowKey] nvarchar(450) NOT NULL,
        [StockCode] nvarchar(450) NULL,
        [DataDate] nvarchar(450) NULL,
        [name] nvarchar(max) NULL,
        [fullname] nvarchar(max) NULL,
        [enname] nvarchar(max) NULL,
        [cn_spell] nvarchar(max) NULL,
        [market] nvarchar(max) NULL,
        [list_status] nvarchar(max) NULL,
        [list_date] nvarchar(max) NULL,
        [delist_date] nvarchar(max) NULL,
        [trade_unit] float NULL,
        [isin] nvarchar(max) NULL,
        [curr_type] nvarchar(max) NULL,
        [PayloadJson] nvarchar(max) NOT NULL DEFAULT N'{}',
        [SyncedAtUtc] nvarchar(max) NOT NULL,
        CONSTRAINT [PK_hk_basic] PRIMARY KEY ([RowKey])
    );
END;

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[hk_basic]', N'U') AND [name] = N'IX_hk_basic_StockCode')
CREATE INDEX [IX_hk_basic_StockCode] ON [dbo].[hk_basic] ([StockCode]);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[hk_basic]', N'U') AND [name] = N'IX_hk_basic_DataDate')
CREATE INDEX [IX_hk_basic_DataDate] ON [dbo].[hk_basic] ([DataDate]);
