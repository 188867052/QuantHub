IF OBJECT_ID(N'[dbo].[ci_index_member]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[ci_index_member] (
        [RowKey] nvarchar(450) NOT NULL,
        [StockCode] nvarchar(450) NULL,
        [DataDate] nvarchar(450) NULL,
        [l1_code] nvarchar(max) NULL,
        [l1_name] nvarchar(max) NULL,
        [l2_code] nvarchar(max) NULL,
        [l2_name] nvarchar(max) NULL,
        [l3_code] nvarchar(max) NULL,
        [l3_name] nvarchar(max) NULL,
        [name] nvarchar(max) NULL,
        [in_date] nvarchar(max) NULL,
        [out_date] nvarchar(max) NULL,
        [is_new] nvarchar(max) NULL,
        [PayloadJson] nvarchar(max) NOT NULL DEFAULT N'{}',
        [SyncedAtUtc] nvarchar(max) NOT NULL,
        CONSTRAINT [PK_ci_index_member] PRIMARY KEY ([RowKey])
    );
END;

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[ci_index_member]', N'U') AND [name] = N'IX_ci_index_member_StockCode')
CREATE INDEX [IX_ci_index_member_StockCode] ON [dbo].[ci_index_member] ([StockCode]);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[ci_index_member]', N'U') AND [name] = N'IX_ci_index_member_DataDate')
CREATE INDEX [IX_ci_index_member_DataDate] ON [dbo].[ci_index_member] ([DataDate]);
