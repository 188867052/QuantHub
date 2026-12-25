IF OBJECT_ID(N'[dbo].[index_basic]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[index_basic] (
        [RowKey] nvarchar(450) NOT NULL,
        [StockCode] nvarchar(450) NULL,
        [DataDate] nvarchar(450) NULL,
        [name] nvarchar(max) NULL,
        [fullname] nvarchar(max) NULL,
        [market] nvarchar(max) NULL,
        [publisher] nvarchar(max) NULL,
        [index_type] nvarchar(max) NULL,
        [category] nvarchar(max) NULL,
        [base_date] nvarchar(max) NULL,
        [base_point] float NULL,
        [list_date] nvarchar(max) NULL,
        [weight_rule] nvarchar(max) NULL,
        [desc] nvarchar(max) NULL,
        [exp_date] nvarchar(max) NULL,
        [PayloadJson] nvarchar(max) NOT NULL DEFAULT N'{}',
        [SyncedAtUtc] nvarchar(max) NOT NULL,
        CONSTRAINT [PK_index_basic] PRIMARY KEY ([RowKey])
    );
END;

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[index_basic]', N'U') AND [name] = N'IX_index_basic_StockCode')
CREATE INDEX [IX_index_basic_StockCode] ON [dbo].[index_basic] ([StockCode]);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[index_basic]', N'U') AND [name] = N'IX_index_basic_DataDate')
CREATE INDEX [IX_index_basic_DataDate] ON [dbo].[index_basic] ([DataDate]);
