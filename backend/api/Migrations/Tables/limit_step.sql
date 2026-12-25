IF OBJECT_ID(N'[dbo].[limit_step]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[limit_step] (
        [RowKey] nvarchar(450) NOT NULL,
        [StockCode] nvarchar(450) NULL,
        [DataDate] nvarchar(450) NULL,
        [name] nvarchar(max) NULL,
        [nums] nvarchar(max) NULL,
        [PayloadJson] nvarchar(max) NOT NULL DEFAULT N'{}',
        [SyncedAtUtc] nvarchar(max) NOT NULL,
        CONSTRAINT [PK_limit_step] PRIMARY KEY ([RowKey])
    );
END;

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[limit_step]', N'U') AND [name] = N'IX_limit_step_StockCode')
CREATE INDEX [IX_limit_step_StockCode] ON [dbo].[limit_step] ([StockCode]);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[limit_step]', N'U') AND [name] = N'IX_limit_step_DataDate')
CREATE INDEX [IX_limit_step_DataDate] ON [dbo].[limit_step] ([DataDate]);
