CREATE TABLE IF NOT EXISTS [ClientTokens] (
    [Id] INTEGER NOT NULL CONSTRAINT [PK_ClientTokens] PRIMARY KEY AUTOINCREMENT,
    [Email] TEXT NOT NULL,
    [TokenHash] TEXT NOT NULL,
    [TokenPrefix] TEXT NOT NULL,
    [TokenCipher] TEXT NULL,
    [TrialRequestId] INTEGER NULL,
    [IssuedAtUtc] TEXT NOT NULL,
    [ExpiresAtUtc] TEXT NOT NULL,
    [IsEnabled] INTEGER NOT NULL DEFAULT 1,
    [CallCount] INTEGER NOT NULL DEFAULT 0,
    [LastCalledAtUtc] TEXT NULL,
    [RevokedAtUtc] TEXT NULL
);

CREATE UNIQUE INDEX IF NOT EXISTS [IX_ClientTokens_TokenHash]
    ON [ClientTokens] ([TokenHash]);

CREATE INDEX IF NOT EXISTS [IX_ClientTokens_Email]
    ON [ClientTokens] ([Email]);

CREATE INDEX IF NOT EXISTS [IX_ClientTokens_TrialRequestId]
    ON [ClientTokens] ([TrialRequestId]);
