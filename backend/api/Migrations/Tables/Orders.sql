CREATE TABLE IF NOT EXISTS [Orders] (
    [Id] INTEGER NOT NULL CONSTRAINT [PK_Orders] PRIMARY KEY AUTOINCREMENT,
    [UserId] INTEGER NOT NULL,
    [OrderNo] TEXT NOT NULL,
    [Status] TEXT NOT NULL,
    [ListAmount] TEXT NOT NULL,
    [CreditAmount] TEXT NOT NULL,
    [TotalAmount] TEXT NOT NULL,
    [CreatedAtUtc] TEXT NOT NULL,
    CONSTRAINT [FK_Orders_Users_UserId]
        FOREIGN KEY ([UserId]) REFERENCES [Users] ([Id]) ON DELETE CASCADE
);

CREATE UNIQUE INDEX IF NOT EXISTS [IX_Orders_OrderNo] ON [Orders] ([OrderNo]);
CREATE INDEX IF NOT EXISTS [IX_Orders_UserId_Id] ON [Orders] ([UserId], [Id]);

CREATE TABLE IF NOT EXISTS [OrderItems] (
    [Id] INTEGER NOT NULL CONSTRAINT [PK_OrderItems] PRIMARY KEY AUTOINCREMENT,
    [OrderId] INTEGER NOT NULL,
    [OfferId] TEXT NOT NULL,
    [Name] TEXT NOT NULL,
    [Kind] TEXT NOT NULL,
    [Price] TEXT NOT NULL,
    CONSTRAINT [FK_OrderItems_Orders_OrderId]
        FOREIGN KEY ([OrderId]) REFERENCES [Orders] ([Id]) ON DELETE CASCADE
);

CREATE INDEX IF NOT EXISTS [IX_OrderItems_OrderId_OfferId] ON [OrderItems] ([OrderId], [OfferId]);
