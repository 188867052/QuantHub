IF OBJECT_ID(N'[dbo].[fina_audit]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[fina_audit] (
        [RowKey] nvarchar(450) NOT NULL,
        [StockCode] nvarchar(450) NULL,
        [DataDate] nvarchar(450) NULL,
        [ann_date] nvarchar(max) NULL,
        [end_date] nvarchar(max) NULL,
        [audit_result] nvarchar(max) NULL,
        [audit_fees] float NULL,
        [audit_agency] nvarchar(max) NULL,
        [audit_sign] nvarchar(max) NULL,
        [PayloadJson] nvarchar(max) NOT NULL DEFAULT N'{}',
        [SyncedAtUtc] nvarchar(max) NOT NULL,
        CONSTRAINT [PK_fina_audit] PRIMARY KEY ([RowKey])
    );
END;

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[fina_audit]', N'U') AND [name] = N'IX_fina_audit_StockCode')
CREATE INDEX [IX_fina_audit_StockCode] ON [dbo].[fina_audit] ([StockCode]);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[fina_audit]', N'U') AND [name] = N'IX_fina_audit_DataDate')
CREATE INDEX [IX_fina_audit_DataDate] ON [dbo].[fina_audit] ([DataDate]);
