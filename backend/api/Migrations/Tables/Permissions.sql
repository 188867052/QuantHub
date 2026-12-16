CREATE TABLE IF NOT EXISTS [Permissions] (
    [PermissionKey] TEXT NOT NULL CONSTRAINT [PK_Permissions] PRIMARY KEY,
    [DisplayName] TEXT NOT NULL,
    [Description] TEXT NOT NULL
);
