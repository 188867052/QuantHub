IF OBJECT_ID(N'[dbo].[DataSets]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[DataSets] (
        [Slug] nvarchar(80) NOT NULL,
        [Name] nvarchar(120) NOT NULL,
        [Market] nvarchar(40) NOT NULL,
        [Frequency] nvarchar(40) NOT NULL,
        [Description] nvarchar(500) NOT NULL,
        [FieldsJson] nvarchar(max) NOT NULL,
        [CoverageStart] date NOT NULL,
        [UpdatedOn] date NOT NULL,
        [RecordCount] bigint NOT NULL,
        CONSTRAINT [PK_DataSets] PRIMARY KEY ([Slug])
    );
END;
