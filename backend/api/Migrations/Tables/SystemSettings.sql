CREATE TABLE IF NOT EXISTS [SystemSettings] (
    [SettingKey] TEXT NOT NULL CONSTRAINT [PK_SystemSettings] PRIMARY KEY,
    [SettingValue] TEXT NOT NULL,
    [ModifiedAtUtc] TEXT NOT NULL
);
