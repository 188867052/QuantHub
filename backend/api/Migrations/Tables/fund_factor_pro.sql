IF OBJECT_ID(N'[dbo].[fund_factor_pro]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[fund_factor_pro] (
        [RowKey] nvarchar(450) NOT NULL,
        [StockCode] nvarchar(450) NULL,
        [DataDate] nvarchar(450) NULL,
        [start_date] nvarchar(max) NULL,
        [end_date] nvarchar(max) NULL,
        [PayloadJson] nvarchar(max) NOT NULL DEFAULT N'{}',
        [SyncedAtUtc] nvarchar(max) NOT NULL,
        CONSTRAINT [PK_fund_factor_pro] PRIMARY KEY ([RowKey])
    );
END;

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[fund_factor_pro]', N'U') AND [name] = N'IX_fund_factor_pro_StockCode')
CREATE INDEX [IX_fund_factor_pro_StockCode] ON [dbo].[fund_factor_pro] ([StockCode]);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[fund_factor_pro]', N'U') AND [name] = N'IX_fund_factor_pro_DataDate')
CREATE INDEX [IX_fund_factor_pro_DataDate] ON [dbo].[fund_factor_pro] ([DataDate]);
