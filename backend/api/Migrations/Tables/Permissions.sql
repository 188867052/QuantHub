IF OBJECT_ID(N'[dbo].[Permissions]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[Permissions] (
        [PermissionKey] nvarchar(100) NOT NULL,
        [DisplayName] nvarchar(120) NOT NULL,
        [Description] nvarchar(500) NOT NULL,
        CONSTRAINT [PK_Permissions] PRIMARY KEY ([PermissionKey])
    );
END;


