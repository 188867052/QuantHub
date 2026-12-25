IF OBJECT_ID(N'[dbo].[limit_cpt_list]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[limit_cpt_list] (
        [RowKey] nvarchar(450) NOT NULL,
        [StockCode] nvarchar(450) NULL,
        [DataDate] nvarchar(450) NULL,
        [name] nvarchar(max) NULL,
        [days] bigint NULL,
        [up_stat] nvarchar(max) NULL,
        [cons_nums] bigint NULL,
        [up_nums] bigint NULL,
        [pct_chg] float NULL,
        [rank] nvarchar(max) NULL,
        [PayloadJson] nvarchar(max) NOT NULL DEFAULT N'{}',
        [SyncedAtUtc] nvarchar(max) NOT NULL,
        CONSTRAINT [PK_limit_cpt_list] PRIMARY KEY ([RowKey])
    );
END;

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[limit_cpt_list]', N'U') AND [name] = N'IX_limit_cpt_list_StockCode')
CREATE INDEX [IX_limit_cpt_list_StockCode] ON [dbo].[limit_cpt_list] ([StockCode]);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[limit_cpt_list]', N'U') AND [name] = N'IX_limit_cpt_list_DataDate')
CREATE INDEX [IX_limit_cpt_list_DataDate] ON [dbo].[limit_cpt_list] ([DataDate]);
