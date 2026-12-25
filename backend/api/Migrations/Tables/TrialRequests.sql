IF OBJECT_ID(N'[dbo].[TrialRequests]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[TrialRequests] (
        [Id] int IDENTITY(1,1) NOT NULL,
        [Email] nvarchar(320) NOT NULL,
        [Company] nvarchar(200) NULL,
        [Purpose] nvarchar(1000) NULL,
        [Status] nvarchar(16) NOT NULL DEFAULT N'Pending',
        [ReviewedAtUtc] datetimeoffset NULL,
        [ReviewNote] nvarchar(500) NULL,
        [TokenId] int NULL,
        [CreatedAtUtc] datetimeoffset NOT NULL,
        CONSTRAINT [PK_TrialRequests] PRIMARY KEY ([Id])
    );
END;

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[TrialRequests]', N'U') AND [name] = N'IX_TrialRequests_Status_Id')
CREATE INDEX [IX_TrialRequests_Status_Id] ON [dbo].[TrialRequests] ([Status], [Id]);

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[TrialRequests]', N'U') AND [name] = N'IX_TrialRequests_Email')
CREATE INDEX [IX_TrialRequests_Email] ON [dbo].[TrialRequests] ([Email]);
