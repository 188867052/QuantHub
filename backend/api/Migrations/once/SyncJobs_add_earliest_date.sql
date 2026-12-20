-- 数据监控页新增「最老数据」列：把每张数据集表的最早数据日期也物化到 SyncJobs。
-- 与 LatestDate 同一刷新链路（启动时 + 同步成功后），列表页一次查询即可同时拿到最早/最新日期。
-- SQLite 不支持 ADD COLUMN IF NOT EXISTS，由 __MigrationLogs 保证本脚本只执行一次。
ALTER TABLE [SyncJobs] ADD COLUMN [EarliestDate] TEXT NULL;
