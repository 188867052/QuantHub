IF OBJECT_ID(N'[dbo].[fina_mainbz]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[fina_mainbz] (
        [RowKey] nvarchar(450) NOT NULL,
        [StockCode] nvarchar(450) NULL,
        [DataDate] nvarchar(450) NULL,
        [end_date] nvarchar(max) NULL,
        [bz_item] nvarchar(max) NULL,
        [bz_code] nvarchar(max) NULL,
        [bz_sales] float NULL,
        [bz_profit] float NULL,
        [bz_cost] float NULL,
        [curr_type] nvarchar(max) NULL,
        [update_flag] nvarchar(max) NULL,
        [PayloadJson] nvarchar(max) NOT NULL DEFAULT N'{}',
        [SyncedAtUtc] nvarchar(max) NOT NULL,
        CONSTRAINT [PK_fina_mainbz] PRIMARY KEY ([RowKey])
    );
END;

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[fina_mainbz]', N'U') AND [name] = N'IX_fina_mainbz_StockCode')
CREATE INDEX [IX_fina_mainbz_StockCode] ON [dbo].[fina_mainbz] ([StockCode]);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[fina_mainbz]', N'U') AND [name] = N'IX_fina_mainbz_DataDate')
CREATE INDEX [IX_fina_mainbz_DataDate] ON [dbo].[fina_mainbz] ([DataDate]);
