CREATE TABLE IF NOT EXISTS [QdcDataScriptLog] (
    [ScriptName] TEXT NOT NULL PRIMARY KEY,
    [AppliedAtUtc] TEXT NOT NULL DEFAULT (strftime('%Y-%m-%dT%H:%M:%fZ', 'now'))
);
