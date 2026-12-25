IF OBJECT_ID(N'[dbo].[ft_limit]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[ft_limit] (
        [RowKey] nvarchar(450) NOT NULL,
        [StockCode] nvarchar(450) NULL,
        [DataDate] nvarchar(450) NULL,
        [name] nvarchar(max) NULL,
        [up_limit] float NULL,
        [down_limit] float NULL,
        [m_ratio] float NULL,
        [cont] nvarchar(max) NULL,
        [exchange] nvarchar(max) NULL,
        [PayloadJson] nvarchar(max) NOT NULL DEFAULT N'{}',
        [SyncedAtUtc] nvarchar(max) NOT NULL,
        CONSTRAINT [PK_ft_limit] PRIMARY KEY ([RowKey])
    );
END;

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[ft_limit]', N'U') AND [name] = N'IX_ft_limit_StockCode')
CREATE INDEX [IX_ft_limit_StockCode] ON [dbo].[ft_limit] ([StockCode]);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[ft_limit]', N'U') AND [name] = N'IX_ft_limit_DataDate')
CREATE INDEX [IX_ft_limit_DataDate] ON [dbo].[ft_limit] ([DataDate]);
