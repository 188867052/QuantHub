CREATE TABLE IF NOT EXISTS [DataApiCallLogs] (
    [Id] INTEGER NOT NULL CONSTRAINT [PK_DataApiCallLogs] PRIMARY KEY AUTOINCREMENT,
    [ApiKey] TEXT NOT NULL,
    [UserEmail] TEXT NULL,
    [ClientIp] TEXT NULL,
    [StatusCode] INTEGER NOT NULL DEFAULT 200,
    [Rows] INTEGER NOT NULL DEFAULT 0,
    [CalledAtUtc] TEXT NOT NULL,
    [CalledAtUnixMs] INTEGER NOT NULL
);

CREATE INDEX IF NOT EXISTS [IX_DataApiCallLogs_CalledAtUnixMs] ON [DataApiCallLogs] ([CalledAtUnixMs]);
CREATE INDEX IF NOT EXISTS [IX_DataApiCallLogs_UserEmail] ON [DataApiCallLogs] ([UserEmail]);
CREATE INDEX IF NOT EXISTS [IX_DataApiCallLogs_ApiKey] ON [DataApiCallLogs] ([ApiKey]);
CREATE INDEX IF NOT EXISTS [IX_DataApiCallLogs_UserEmail_CalledAtUnixMs]
    ON [DataApiCallLogs] ([UserEmail], [CalledAtUnixMs]);
