IF OBJECT_ID(N'[dbo].[Notifications]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[Notifications] (
        [Id] int IDENTITY(1,1) NOT NULL,
        [UserId] int NOT NULL,
        [Kind] nvarchar(24) NOT NULL,
        [Title] nvarchar(120) NOT NULL,
        [Message] nvarchar(500) NOT NULL,
        [LinkUrl] nvarchar(200) NULL,
        [IsRead] bit NOT NULL CONSTRAINT [DF_Notifications_IsRead] DEFAULT 0,
        [CreatedAtUtc] datetimeoffset NOT NULL,
        [ReadAtUtc] datetimeoffset NULL,
        CONSTRAINT [PK_Notifications] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_Notifications_Users_UserId]
            FOREIGN KEY ([UserId]) REFERENCES [dbo].[Users] ([Id]) ON DELETE CASCADE
    );
END;

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [name] = N'IX_Notifications_UserId_Id' AND [object_id] = OBJECT_ID(N'[dbo].[Notifications]'))
    CREATE INDEX [IX_Notifications_UserId_Id] ON [dbo].[Notifications] ([UserId], [Id]);

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [name] = N'IX_Notifications_UserId_IsRead' AND [object_id] = OBJECT_ID(N'[dbo].[Notifications]'))
    CREATE INDEX [IX_Notifications_UserId_IsRead] ON [dbo].[Notifications] ([UserId], [IsRead]);
