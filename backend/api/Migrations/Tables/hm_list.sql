IF OBJECT_ID(N'[dbo].[hm_list]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[hm_list] (
        [RowKey] nvarchar(450) NOT NULL,
        [StockCode] nvarchar(450) NULL,
        [DataDate] nvarchar(450) NULL,
        [name] nvarchar(max) NULL,
        [desc] nvarchar(max) NULL,
        [orgs] nvarchar(max) NULL,
        [PayloadJson] nvarchar(max) NOT NULL DEFAULT N'{}',
        [SyncedAtUtc] nvarchar(max) NOT NULL,
        CONSTRAINT [PK_hm_list] PRIMARY KEY ([RowKey])
    );
END;

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[hm_list]', N'U') AND [name] = N'IX_hm_list_StockCode')
CREATE INDEX [IX_hm_list_StockCode] ON [dbo].[hm_list] ([StockCode]);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[hm_list]', N'U') AND [name] = N'IX_hm_list_DataDate')
CREATE INDEX [IX_hm_list_DataDate] ON [dbo].[hm_list] ([DataDate]);
