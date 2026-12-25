IF OBJECT_ID(N'[dbo].[Roles]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[Roles] (
        [RoleKey] nvarchar(64) NOT NULL,
        [DisplayName] nvarchar(120) NOT NULL,
        [Description] nvarchar(500) NOT NULL,
        CONSTRAINT [PK_Roles] PRIMARY KEY ([RoleKey])
    );
END;


