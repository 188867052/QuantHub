IF OBJECT_ID(N'[dbo].[QdcDataScriptLog]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[QdcDataScriptLog] (
        [ScriptName] nvarchar(255) NOT NULL,
        [AppliedAtUtc] datetime2 NOT NULL CONSTRAINT [DF_QdcDataScriptLog_AppliedAtUtc] DEFAULT SYSUTCDATETIME(),
        CONSTRAINT [PK_QdcDataScriptLog] PRIMARY KEY ([ScriptName])
    );
END;
