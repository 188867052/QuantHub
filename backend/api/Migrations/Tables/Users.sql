IF OBJECT_ID(N'[dbo].[Users]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[Users] (
        [Id] int IDENTITY(1,1) NOT NULL,
        [Email] nvarchar(320) NOT NULL,
        [PasswordHash] nvarchar(256) NOT NULL,
        [CreatedAtUtc] datetime2 NOT NULL,
        CONSTRAINT [PK_Users] PRIMARY KEY ([Id])
    );
END;

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[Users]', N'U') AND [name] = N'IX_Users_Email')
CREATE UNIQUE INDEX [IX_Users_Email] ON [dbo].[Users] ([Email]);
