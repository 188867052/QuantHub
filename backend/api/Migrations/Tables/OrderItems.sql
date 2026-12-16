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
