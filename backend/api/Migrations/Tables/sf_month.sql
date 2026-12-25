IF OBJECT_ID(N'[dbo].[sf_month]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[sf_month] (
        [RowKey] nvarchar(450) NOT NULL,
        [StockCode] nvarchar(450) NULL,
        [DataDate] nvarchar(450) NULL,
        [month] nvarchar(max) NULL,
        [inc_month] float NULL,
        [inc_cumval] float NULL,
        [stk_endval] float NULL,
        [PayloadJson] nvarchar(max) NOT NULL DEFAULT N'{}',
        [SyncedAtUtc] nvarchar(max) NOT NULL,
        CONSTRAINT [PK_sf_month] PRIMARY KEY ([RowKey])
    );
END;

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[sf_month]', N'U') AND [name] = N'IX_sf_month_StockCode')
CREATE INDEX [IX_sf_month_StockCode] ON [dbo].[sf_month] ([StockCode]);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[sf_month]', N'U') AND [name] = N'IX_sf_month_DataDate')
CREATE INDEX [IX_sf_month_DataDate] ON [dbo].[sf_month] ([DataDate]);
