IF OBJECT_ID(N'[dbo].[DataApiQuotas]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[DataApiQuotas] (
        [UserEmail] nvarchar(320) NOT NULL,
        [DailyLimit] int NOT NULL DEFAULT 0,
        [UpdatedAtUtc] datetimeoffset NOT NULL,
        CONSTRAINT [PK_DataApiQuotas] PRIMARY KEY ([UserEmail])
    );
END;


