CREATE TABLE IF NOT EXISTS [DataSets] (
    [Slug] TEXT NOT NULL CONSTRAINT [PK_DataSets] PRIMARY KEY,
    [Name] TEXT NOT NULL,
    [Market] TEXT NOT NULL,
    [Frequency] TEXT NOT NULL,
    [Description] TEXT NOT NULL,
    [FieldsJson] TEXT NOT NULL,
    [CoverageStart] TEXT NOT NULL,
    [UpdatedOn] TEXT NOT NULL,
    [RecordCount] INTEGER NOT NULL
);
