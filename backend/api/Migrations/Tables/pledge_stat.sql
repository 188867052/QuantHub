IF OBJECT_ID(N'[dbo].[pledge_stat]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[pledge_stat] (
        [RowKey] nvarchar(450) NOT NULL,
        [StockCode] nvarchar(450) NULL,
        [DataDate] nvarchar(450) NULL,
        [end_date] nvarchar(max) NULL,
        [pledge_count] bigint NULL,
        [unrest_pledge] float NULL,
        [rest_pledge] float NULL,
        [total_share] float NULL,
        [pledge_ratio] float NULL,
        [PayloadJson] nvarchar(max) NOT NULL DEFAULT N'{}',
        [SyncedAtUtc] nvarchar(max) NOT NULL,
        CONSTRAINT [PK_pledge_stat] PRIMARY KEY ([RowKey])
    );
END;

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[pledge_stat]', N'U') AND [name] = N'IX_pledge_stat_StockCode')
CREATE INDEX [IX_pledge_stat_StockCode] ON [dbo].[pledge_stat] ([StockCode]);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[pledge_stat]', N'U') AND [name] = N'IX_pledge_stat_DataDate')
CREATE INDEX [IX_pledge_stat_DataDate] ON [dbo].[pledge_stat] ([DataDate]);
