IF OBJECT_ID(N'[dbo].[kpl_concept_cons]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[kpl_concept_cons] (
        [RowKey] nvarchar(450) NOT NULL,
        [StockCode] nvarchar(450) NULL,
        [DataDate] nvarchar(450) NULL,
        [name] nvarchar(max) NULL,
        [con_name] nvarchar(max) NULL,
        [con_code] nvarchar(max) NULL,
        [desc] nvarchar(max) NULL,
        [hot_num] bigint NULL,
        [PayloadJson] nvarchar(max) NOT NULL DEFAULT N'{}',
        [SyncedAtUtc] nvarchar(max) NOT NULL,
        CONSTRAINT [PK_kpl_concept_cons] PRIMARY KEY ([RowKey])
    );
END;

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[kpl_concept_cons]', N'U') AND [name] = N'IX_kpl_concept_cons_StockCode')
CREATE INDEX [IX_kpl_concept_cons_StockCode] ON [dbo].[kpl_concept_cons] ([StockCode]);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[kpl_concept_cons]', N'U') AND [name] = N'IX_kpl_concept_cons_DataDate')
CREATE INDEX [IX_kpl_concept_cons_DataDate] ON [dbo].[kpl_concept_cons] ([DataDate]);
