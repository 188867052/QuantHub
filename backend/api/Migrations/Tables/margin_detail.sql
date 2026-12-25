IF OBJECT_ID(N'[dbo].[margin_detail]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[margin_detail] (
        [RowKey] nvarchar(450) NOT NULL,
        [StockCode] nvarchar(450) NULL,
        [DataDate] nvarchar(450) NULL,
        [name] nvarchar(max) NULL,
        [rzye] float NULL,
        [rqye] float NULL,
        [rzmre] float NULL,
        [rqyl] float NULL,
        [rzche] float NULL,
        [rqchl] float NULL,
        [rqmcl] float NULL,
        [rzrqye] float NULL,
        [PayloadJson] nvarchar(max) NOT NULL DEFAULT N'{}',
        [SyncedAtUtc] nvarchar(max) NOT NULL,
        CONSTRAINT [PK_margin_detail] PRIMARY KEY ([RowKey])
    );
END;

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[margin_detail]', N'U') AND [name] = N'IX_margin_detail_StockCode')
CREATE INDEX [IX_margin_detail_StockCode] ON [dbo].[margin_detail] ([StockCode]);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[margin_detail]', N'U') AND [name] = N'IX_margin_detail_DataDate')
CREATE INDEX [IX_margin_detail_DataDate] ON [dbo].[margin_detail] ([DataDate]);
