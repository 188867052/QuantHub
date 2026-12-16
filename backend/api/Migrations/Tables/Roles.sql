CREATE TABLE IF NOT EXISTS [Roles] (
    [RoleKey] TEXT NOT NULL CONSTRAINT [PK_Roles] PRIMARY KEY,
    [DisplayName] TEXT NOT NULL,
    [Description] TEXT NOT NULL
);
