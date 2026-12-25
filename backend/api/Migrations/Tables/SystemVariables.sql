IF OBJECT_ID(N'[dbo].[SystemVariables]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[SystemVariables] (
        [VariableName] nvarchar(120) NOT NULL,
        [VariableValue] nvarchar(1000) NOT NULL,
        [ValueType] nvarchar(20) NULL,
        [Description] nvarchar(300) NULL,
        [IsSecret] bit NOT NULL DEFAULT 0,
        [UpdatedAtUtc] datetime2 NOT NULL,
        CONSTRAINT [PK_SystemVariables] PRIMARY KEY ([VariableName])
    );
END;


