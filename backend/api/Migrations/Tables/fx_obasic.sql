IF OBJECT_ID(N'[dbo].[fx_obasic]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[fx_obasic] (
        [RowKey] nvarchar(450) NOT NULL,
        [StockCode] nvarchar(450) NULL,
        [DataDate] nvarchar(450) NULL,
        [name] nvarchar(max) NULL,
        [classify] nvarchar(max) NULL,
        [exchange] nvarchar(max) NULL,
        [min_unit] float NULL,
        [max_unit] float NULL,
        [pip] float NULL,
        [pip_cost] float NULL,
        [traget_spread] float NULL,
        [min_stop_distance] float NULL,
        [trading_hours] nvarchar(max) NULL,
        [break_time] nvarchar(max) NULL,
        [PayloadJson] nvarchar(max) NOT NULL DEFAULT N'{}',
        [SyncedAtUtc] nvarchar(max) NOT NULL,
        CONSTRAINT [PK_fx_obasic] PRIMARY KEY ([RowKey])
    );
END;

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[fx_obasic]', N'U') AND [name] = N'IX_fx_obasic_StockCode')
CREATE INDEX [IX_fx_obasic_StockCode] ON [dbo].[fx_obasic] ([StockCode]);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[fx_obasic]', N'U') AND [name] = N'IX_fx_obasic_DataDate')
CREATE INDEX [IX_fx_obasic_DataDate] ON [dbo].[fx_obasic] ([DataDate]);
