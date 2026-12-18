CREATE TABLE IF NOT EXISTS [TushareApiCalls] (
    [Id] INTEGER NOT NULL CONSTRAINT [PK_TushareApiCalls] PRIMARY KEY AUTOINCREMENT,
    [ApiName] TEXT NOT NULL,
    [Source] TEXT NULL,
    [Success] INTEGER NOT NULL DEFAULT 1,
    [Rows] INTEGER NOT NULL DEFAULT 0,
    [DurationMs] INTEGER NOT NULL DEFAULT 0,
    [CalledAtUtc] TEXT NOT NULL,
    [CalledAtUnixMs] INTEGER NOT NULL,
    [ErrorMessage] TEXT NULL
);

CREATE INDEX IF NOT EXISTS [IX_TushareApiCalls_CalledAtUnixMs] ON [TushareApiCalls] ([CalledAtUnixMs]);
CREATE INDEX IF NOT EXISTS [IX_TushareApiCalls_ApiName] ON [TushareApiCalls] ([ApiName]);
