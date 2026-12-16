-- 一次性结构升级：为 ApiLogs 增加可比较的 UTC Unix 毫秒列，并回填已有日志。
-- 与 SQLite 版本对应；补列只做一次，由 __MigrationLogs 记录执行状态。
IF COL_LENGTH('dbo.ApiLogs', 'RequestedAtUnixMs') IS NULL
    ALTER TABLE [dbo].[ApiLogs] ADD [RequestedAtUnixMs] bigint NOT NULL
        CONSTRAINT [DF_ApiLogs_RequestedAtUnixMs] DEFAULT 0;

-- 动态 SQL 避免同一批次内引用刚添加的新列时出现编译期名称解析错误。
EXEC sp_executesql N'UPDATE [dbo].[ApiLogs]
    SET [RequestedAtUnixMs] = DATEDIFF_BIG(MILLISECOND,
        CONVERT(datetimeoffset, ''1970-01-01T00:00:00+00:00''), [RequestedAtUtc])
    WHERE [RequestedAtUnixMs] = 0;';

EXEC sp_executesql N'IF NOT EXISTS (
        SELECT 1 FROM sys.indexes
        WHERE [name] = N''IX_ApiLogs_RequestedAtUnixMs'' AND [object_id] = OBJECT_ID(N''[dbo].[ApiLogs]''))
    CREATE INDEX [IX_ApiLogs_RequestedAtUnixMs] ON [dbo].[ApiLogs] ([RequestedAtUnixMs]);';
