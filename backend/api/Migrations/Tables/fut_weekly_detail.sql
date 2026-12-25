IF OBJECT_ID(N'[dbo].[fut_weekly_detail]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[fut_weekly_detail] (
        [RowKey] nvarchar(450) NOT NULL,
        [StockCode] nvarchar(450) NULL,
        [DataDate] nvarchar(450) NULL,
        [exchange] nvarchar(max) NULL,
        [prd] nvarchar(max) NULL,
        [name] nvarchar(max) NULL,
        [vol] bigint NULL,
        [vol_yoy] float NULL,
        [amount] float NULL,
        [amout_yoy] float NULL,
        [cumvol] bigint NULL,
        [cumvol_yoy] float NULL,
        [cumamt] float NULL,
        [cumamt_yoy] float NULL,
        [open_interest] bigint NULL,
        [interest_wow] float NULL,
        [mc_close] float NULL,
        [close_wow] float NULL,
        [week] nvarchar(max) NULL,
        [week_date] nvarchar(max) NULL,
        [PayloadJson] nvarchar(max) NOT NULL DEFAULT N'{}',
        [SyncedAtUtc] nvarchar(max) NOT NULL,
        CONSTRAINT [PK_fut_weekly_detail] PRIMARY KEY ([RowKey])
    );
END;

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[fut_weekly_detail]', N'U') AND [name] = N'IX_fut_weekly_detail_StockCode')
CREATE INDEX [IX_fut_weekly_detail_StockCode] ON [dbo].[fut_weekly_detail] ([StockCode]);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[fut_weekly_detail]', N'U') AND [name] = N'IX_fut_weekly_detail_DataDate')
CREATE INDEX [IX_fut_weekly_detail_DataDate] ON [dbo].[fut_weekly_detail] ([DataDate]);
