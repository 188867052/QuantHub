IF OBJECT_ID(N'[dbo].[fut_wsr]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[fut_wsr] (
        [RowKey] nvarchar(450) NOT NULL,
        [StockCode] nvarchar(450) NULL,
        [DataDate] nvarchar(450) NULL,
        [symbol] nvarchar(max) NULL,
        [fut_name] nvarchar(max) NULL,
        [warehouse] nvarchar(max) NULL,
        [wh_id] nvarchar(max) NULL,
        [pre_vol] bigint NULL,
        [vol] bigint NULL,
        [vol_chg] bigint NULL,
        [area] nvarchar(max) NULL,
        [year] nvarchar(max) NULL,
        [grade] nvarchar(max) NULL,
        [brand] nvarchar(max) NULL,
        [place] nvarchar(max) NULL,
        [pd] bigint NULL,
        [is_ct] nvarchar(max) NULL,
        [unit] nvarchar(max) NULL,
        [exchange] nvarchar(max) NULL,
        [fore_vol] nvarchar(max) NULL,
        [PayloadJson] nvarchar(max) NOT NULL DEFAULT N'{}',
        [SyncedAtUtc] nvarchar(max) NOT NULL,
        CONSTRAINT [PK_fut_wsr] PRIMARY KEY ([RowKey])
    );
END;

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[fut_wsr]', N'U') AND [name] = N'IX_fut_wsr_StockCode')
CREATE INDEX [IX_fut_wsr_StockCode] ON [dbo].[fut_wsr] ([StockCode]);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[fut_wsr]', N'U') AND [name] = N'IX_fut_wsr_DataDate')
CREATE INDEX [IX_fut_wsr_DataDate] ON [dbo].[fut_wsr] ([DataDate]);
