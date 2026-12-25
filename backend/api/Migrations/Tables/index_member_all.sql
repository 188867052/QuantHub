IF OBJECT_ID(N'[dbo].[index_member_all]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[index_member_all] (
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
        CONSTRAINT [PK_index_member_all] PRIMARY KEY ([RowKey])
    );
END;

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[index_member_all]', N'U') AND [name] = N'IX_index_member_all_StockCode')
CREATE INDEX [IX_index_member_all_StockCode] ON [dbo].[index_member_all] ([StockCode]);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[index_member_all]', N'U') AND [name] = N'IX_index_member_all_DataDate')
CREATE INDEX [IX_index_member_all_DataDate] ON [dbo].[index_member_all] ([DataDate]);
