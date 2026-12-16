IF OBJECT_ID(N'[dbo].[SupportTickets]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[SupportTickets] (
        [Id] int IDENTITY(1,1) NOT NULL,
        [UserId] int NOT NULL,
        [Type] nvarchar(32) NOT NULL,
        [Subject] nvarchar(120) NOT NULL,
        [Message] nvarchar(4000) NOT NULL,
        [Market] nvarchar(80) NULL,
        [Symbols] nvarchar(1000) NULL,
        [Frequency] nvarchar(80) NULL,
        [DateFrom] date NULL,
        [DateTo] date NULL,
        [RequestedFields] nvarchar(1000) NULL,
        [Status] nvarchar(24) NOT NULL,
        [CreatedAtUtc] datetimeoffset NOT NULL,
        CONSTRAINT [PK_SupportTickets] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_SupportTickets_Users_UserId]
            FOREIGN KEY ([UserId]) REFERENCES [dbo].[Users] ([Id]) ON DELETE CASCADE
    );
END;

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [name] = N'IX_SupportTickets_UserId_Id' AND [object_id] = OBJECT_ID(N'[dbo].[SupportTickets]'))
    CREATE INDEX [IX_SupportTickets_UserId_Id]
        ON [dbo].[SupportTickets] ([UserId], [Id]);
