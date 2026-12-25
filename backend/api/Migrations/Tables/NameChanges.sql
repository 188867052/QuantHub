IF OBJECT_ID(N'[dbo].[NameChanges]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[NameChanges] (
        [TsCode] nvarchar(32) NOT NULL,
        [StartDate] nvarchar(8) NOT NULL,
        [Name] nvarchar(64) NOT NULL,
        [EndDate] nvarchar(8) NULL,
        [AnnDate] nvarchar(8) NULL,
        [ChangeReason] nvarchar(200) NULL,
        [SyncedAtUtc] datetime2 NOT NULL,
        CONSTRAINT [PK_NameChanges] PRIMARY KEY ([TsCode], [StartDate], [Name])
    );
END;

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[NameChanges]', N'U') AND [name] = N'IX_NameChanges_TsCode')
CREATE INDEX [IX_NameChanges_TsCode] ON [dbo].[NameChanges] ([TsCode]);
