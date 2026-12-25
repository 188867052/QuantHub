IF OBJECT_ID(N'[dbo].[SystemSettings]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[SystemSettings] (
        [SettingKey] nvarchar(100) NOT NULL,
        [SettingValue] nvarchar(500) NOT NULL,
        [ModifiedAtUtc] datetimeoffset NOT NULL,
        CONSTRAINT [PK_SystemSettings] PRIMARY KEY ([SettingKey])
    );
END;


