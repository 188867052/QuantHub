IF OBJECT_ID(N'[dbo].[tdx_member]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[tdx_member] (
        [RowKey] nvarchar(450) NOT NULL,
        [StockCode] nvarchar(450) NULL,
        [DataDate] nvarchar(450) NULL,
        [con_code] nvarchar(max) NULL,
        [con_name] nvarchar(max) NULL,
        [PayloadJson] nvarchar(max) NOT NULL DEFAULT N'{}',
        [SyncedAtUtc] nvarchar(max) NOT NULL,
        CONSTRAINT [PK_tdx_member] PRIMARY KEY ([RowKey])
    );
END;

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[tdx_member]', N'U') AND [name] = N'IX_tdx_member_StockCode')
CREATE INDEX [IX_tdx_member_StockCode] ON [dbo].[tdx_member] ([StockCode]);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[tdx_member]', N'U') AND [name] = N'IX_tdx_member_DataDate')
CREATE INDEX [IX_tdx_member_DataDate] ON [dbo].[tdx_member] ([DataDate]);
