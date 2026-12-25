IF OBJECT_ID(N'[dbo].[broker_recommend]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[broker_recommend] (
        [RowKey] nvarchar(450) NOT NULL,
        [StockCode] nvarchar(450) NULL,
        [DataDate] nvarchar(450) NULL,
        [month] nvarchar(max) NULL,
        [broker] nvarchar(max) NULL,
        [name] nvarchar(max) NULL,
        [PayloadJson] nvarchar(max) NOT NULL DEFAULT N'{}',
        [SyncedAtUtc] nvarchar(max) NOT NULL,
        CONSTRAINT [PK_broker_recommend] PRIMARY KEY ([RowKey])
    );
END;

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[broker_recommend]', N'U') AND [name] = N'IX_broker_recommend_StockCode')
CREATE INDEX [IX_broker_recommend_StockCode] ON [dbo].[broker_recommend] ([StockCode]);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[broker_recommend]', N'U') AND [name] = N'IX_broker_recommend_DataDate')
CREATE INDEX [IX_broker_recommend_DataDate] ON [dbo].[broker_recommend] ([DataDate]);
