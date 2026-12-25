IF OBJECT_ID(N'[dbo].[fund_manager]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[fund_manager] (
        [RowKey] nvarchar(450) NOT NULL,
        [StockCode] nvarchar(450) NULL,
        [DataDate] nvarchar(450) NULL,
        [ann_date] nvarchar(max) NULL,
        [name] nvarchar(max) NULL,
        [gender] nvarchar(max) NULL,
        [birth_year] nvarchar(max) NULL,
        [edu] nvarchar(max) NULL,
        [nationality] nvarchar(max) NULL,
        [begin_date] nvarchar(max) NULL,
        [end_date] nvarchar(max) NULL,
        [resume] nvarchar(max) NULL,
        [PayloadJson] nvarchar(max) NOT NULL DEFAULT N'{}',
        [SyncedAtUtc] nvarchar(max) NOT NULL,
        CONSTRAINT [PK_fund_manager] PRIMARY KEY ([RowKey])
    );
END;

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[fund_manager]', N'U') AND [name] = N'IX_fund_manager_StockCode')
CREATE INDEX [IX_fund_manager_StockCode] ON [dbo].[fund_manager] ([StockCode]);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[fund_manager]', N'U') AND [name] = N'IX_fund_manager_DataDate')
CREATE INDEX [IX_fund_manager_DataDate] ON [dbo].[fund_manager] ([DataDate]);
