CREATE TABLE IF NOT EXISTS [SystemVariables] (
    [VariableName] TEXT NOT NULL CONSTRAINT [PK_SystemVariables] PRIMARY KEY,
    [VariableValue] TEXT NOT NULL,
    [ValueType] TEXT NULL,
    [Description] TEXT NULL,
    [IsSecret] INTEGER NOT NULL DEFAULT 0,
    [UpdatedAtUtc] TEXT NOT NULL
);
