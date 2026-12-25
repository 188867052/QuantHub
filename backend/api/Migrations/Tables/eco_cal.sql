IF OBJECT_ID(N'[dbo].[eco_cal]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[eco_cal] (
        [RowKey] nvarchar(450) NOT NULL,
        [StockCode] nvarchar(450) NULL,
        [DataDate] nvarchar(450) NULL,
        [time] nvarchar(max) NULL,
        [currency] nvarchar(max) NULL,
        [country] nvarchar(max) NULL,
        [event] nvarchar(max) NULL,
        [value] nvarchar(max) NULL,
        [pre_value] nvarchar(max) NULL,
        [fore_value] nvarchar(max) NULL,
        [PayloadJson] nvarchar(max) NOT NULL DEFAULT N'{}',
        [SyncedAtUtc] nvarchar(max) NOT NULL,
        CONSTRAINT [PK_eco_cal] PRIMARY KEY ([RowKey])
    );
END;

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[eco_cal]', N'U') AND [name] = N'IX_eco_cal_StockCode')
CREATE INDEX [IX_eco_cal_StockCode] ON [dbo].[eco_cal] ([StockCode]);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[eco_cal]', N'U') AND [name] = N'IX_eco_cal_DataDate')
CREATE INDEX [IX_eco_cal_DataDate] ON [dbo].[eco_cal] ([DataDate]);
