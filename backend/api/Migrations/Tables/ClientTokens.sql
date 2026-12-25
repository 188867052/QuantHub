IF OBJECT_ID(N'[dbo].[ClientTokens]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[ClientTokens] (
        [Id] int IDENTITY(1,1) NOT NULL,
        [Email] nvarchar(320) NOT NULL,
        [TokenHash] nvarchar(64) NOT NULL,
        [TokenPrefix] nvarchar(32) NOT NULL,
        [TokenCipher] nvarchar(max) NULL,
        [TrialRequestId] int NULL,
        [IssuedAtUtc] datetimeoffset NOT NULL,
        [ExpiresAtUtc] datetimeoffset NOT NULL,
        [IsEnabled] bit NOT NULL DEFAULT 1,
        [CallCount] bigint NOT NULL DEFAULT 0,
        [LastCalledAtUtc] datetimeoffset NULL,
        [RevokedAtUtc] datetimeoffset NULL,
        CONSTRAINT [PK_ClientTokens] PRIMARY KEY ([Id])
    );
END;

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[ClientTokens]', N'U') AND [name] = N'IX_ClientTokens_TokenHash')
CREATE UNIQUE INDEX [IX_ClientTokens_TokenHash] ON [dbo].[ClientTokens] ([TokenHash]);

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[ClientTokens]', N'U') AND [name] = N'IX_ClientTokens_Email')
CREATE INDEX [IX_ClientTokens_Email] ON [dbo].[ClientTokens] ([Email]);

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[ClientTokens]', N'U') AND [name] = N'IX_ClientTokens_TrialRequestId')
CREATE INDEX [IX_ClientTokens_TrialRequestId] ON [dbo].[ClientTokens] ([TrialRequestId]);
