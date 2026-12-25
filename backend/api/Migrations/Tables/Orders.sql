IF OBJECT_ID(N'[dbo].[Orders]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[Orders] (
        [Id] int IDENTITY(1,1) NOT NULL,
        [UserId] int NOT NULL,
        [OrderNo] nvarchar(40) NOT NULL,
        [Status] nvarchar(24) NOT NULL,
        [ListAmount] decimal(18, 2) NOT NULL,
        [CreditAmount] decimal(18, 2) NOT NULL,
        [TotalAmount] decimal(18, 2) NOT NULL,
        [CreatedAtUtc] datetimeoffset NOT NULL,
        CONSTRAINT [FK_Orders_Users_UserId] FOREIGN KEY ([UserId]) REFERENCES [dbo].[Users] ([Id]) ON DELETE CASCADE,
        CONSTRAINT [PK_Orders] PRIMARY KEY ([Id])
    );
END;

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[Orders]', N'U') AND [name] = N'IX_Orders_OrderNo')
CREATE UNIQUE INDEX [IX_Orders_OrderNo] ON [dbo].[Orders] ([OrderNo]);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE [object_id] = OBJECT_ID(N'[dbo].[Orders]', N'U') AND [name] = N'IX_Orders_UserId_Id')
CREATE INDEX [IX_Orders_UserId_Id] ON [dbo].[Orders] ([UserId], [Id]);
