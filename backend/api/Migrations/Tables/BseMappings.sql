IF OBJECT_ID(N'[dbo].[BseMappings]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[BseMappings] (
        [OCode] nvarchar(16) NOT NULL,
        [NCode] nvarchar(16) NOT NULL,
        [Name] nvarchar(64) NULL,
        [ListDate] nvarchar(8) NULL,
        [SyncedAtUtc] datetime2 NOT NULL,
        CONSTRAINT [PK_BseMappings] PRIMARY KEY ([OCode], [NCode])
    );
END;


