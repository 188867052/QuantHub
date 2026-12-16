-- 一次性结构升级：为 ApiLogs 增加可比较的 UTC Unix 毫秒列，并回填已有日志。
-- SQLite 不支持 ADD COLUMN IF NOT EXISTS，因此补列只做一次，由 __MigrationLogs 记录执行状态。
-- 全新数据库由 Tables/ApiLogs.sql 建表后，同样由本脚本补列与建索引。
ALTER TABLE [ApiLogs] ADD COLUMN [RequestedAtUnixMs] INTEGER NOT NULL DEFAULT 0;

UPDATE [ApiLogs]
SET [RequestedAtUnixMs] = COALESCE(CAST(strftime('%s', [RequestedAtUtc]) AS INTEGER) * 1000, 0)
WHERE [RequestedAtUnixMs] = 0;

CREATE INDEX IF NOT EXISTS [IX_ApiLogs_RequestedAtUnixMs] ON [ApiLogs] ([RequestedAtUnixMs]);
