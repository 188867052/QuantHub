IF OBJECT_ID(N'[dbo].[cn_gdp]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[cn_gdp] (
        [RowKey] nvarchar(450) NOT NULL,
        [StockCode] nvarchar(450) NULL,
        [DataDate] nvarchar(450) NULL,
        [quarter] nvarchar(max) NULL,
        [gdp] float NULL,
        [gdp_yoy] float NULL,
        [pi] float NULL,
        [pi_yoy] float NULL,
        [si] float NULL,
        [si_yoy] float NULL,
        [ti] float NULL,
        [ti_yoy] float NULL,
        [PayloadJson] nvarchar(max) NOT NULL DEFAULT N'{}',
        [SyncedAtUtc] nvarchar(max) NOT NULL,
        CONSTRAINT [PK_cn_gdp] PRIMARY KEY ([RowKey])
    );
END;

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[cn_gdp]', N'U') AND [name] = N'IX_cn_gdp_StockCode')
CREATE INDEX [IX_cn_gdp_StockCode] ON [dbo].[cn_gdp] ([StockCode]);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[cn_gdp]', N'U') AND [name] = N'IX_cn_gdp_DataDate')
CREATE INDEX [IX_cn_gdp_DataDate] ON [dbo].[cn_gdp] ([DataDate]);
