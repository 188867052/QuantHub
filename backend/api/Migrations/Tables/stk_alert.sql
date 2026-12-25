IF OBJECT_ID(N'[dbo].[stk_alert]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[stk_alert] (
        [RowKey] nvarchar(450) NOT NULL,
        [StockCode] nvarchar(450) NULL,
        [DataDate] nvarchar(450) NULL,
        [name] nvarchar(max) NULL,
        [start_date] nvarchar(max) NULL,
        [end_date] nvarchar(max) NULL,
        [type] nvarchar(max) NULL,
        [PayloadJson] nvarchar(max) NOT NULL DEFAULT N'{}',
        [SyncedAtUtc] nvarchar(max) NOT NULL,
        CONSTRAINT [PK_stk_alert] PRIMARY KEY ([RowKey])
    );
END;

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[stk_alert]', N'U') AND [name] = N'IX_stk_alert_StockCode')
CREATE INDEX [IX_stk_alert_StockCode] ON [dbo].[stk_alert] ([StockCode]);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[stk_alert]', N'U') AND [name] = N'IX_stk_alert_DataDate')
CREATE INDEX [IX_stk_alert_DataDate] ON [dbo].[stk_alert] ([DataDate]);
