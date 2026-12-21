CREATE TABLE IF NOT EXISTS [ApiLogs] (
    [Id] INTEGER NOT NULL CONSTRAINT [PK_ApiLogs] PRIMARY KEY AUTOINCREMENT,
    [RequestedAtUtc] TEXT NOT NULL,
    [Method] TEXT NOT NULL,
    [Path] TEXT NOT NULL,
    [QueryString] TEXT NULL,
    [RouteTemplate] TEXT NULL,
    [StatusCode] INTEGER NOT NULL,
    [DurationMs] INTEGER NOT NULL DEFAULT 0,
    [Succeeded] INTEGER NOT NULL DEFAULT 1,
    [UserId] INTEGER NULL,
    [UserEmail] TEXT NULL,
    [ClientIp] TEXT NULL,
    [UserAgent] TEXT NULL,
    [RequestBody] TEXT NULL,
    [ErrorMessage] TEXT NULL,
    [RequestedAtUnixMs] INTEGER NOT NULL DEFAULT 0
);

-- 历史遗留索引：线上库已存在，保留定义以免全新库与线上结构不一致。
CREATE INDEX IF NOT EXISTS [IX_ApiLogs_RequestedAtUtc] ON [ApiLogs] ([RequestedAtUtc]);
CREATE INDEX IF NOT EXISTS [IX_ApiLogs_StatusCode] ON [ApiLogs] ([StatusCode]);
CREATE INDEX IF NOT EXISTS [IX_ApiLogs_Path] ON [ApiLogs] ([Path]);
CREATE INDEX IF NOT EXISTS [IX_ApiLogs_UserEmail] ON [ApiLogs] ([UserEmail]);
CREATE INDEX IF NOT EXISTS [IX_ApiLogs_RequestedAtUnixMs] ON [ApiLogs] ([RequestedAtUnixMs]);
