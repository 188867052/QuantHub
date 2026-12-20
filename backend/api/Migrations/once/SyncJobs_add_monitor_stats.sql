-- 一次性结构升级：同步任务表增加数据监控页的物化统计字段。
-- 数据监控列表页原来对当前页每张业务表逐表执行 MAX(日期)/MAX(SyncedAtUtc)/PRAGMA，
-- 在无索引日期列上是全表扫描，页数多时明显变慢。这里把统计结果物化到 SyncJobs，
-- 由启动时与同步成功后统一刷新，页面一次查询即可拿到全部指标。
-- SQLite 不支持 ADD COLUMN IF NOT EXISTS，补列只做一次，由 __MigrationLogs 记录执行状态；
-- 全新数据库由 Tables/SyncJobs.sql 建表后同样由本脚本补列。
ALTER TABLE [SyncJobs] ADD COLUMN [RowCount] INTEGER NULL;
ALTER TABLE [SyncJobs] ADD COLUMN [ColumnCount] INTEGER NULL;
ALTER TABLE [SyncJobs] ADD COLUMN [LatestDate] TEXT NULL;
ALTER TABLE [SyncJobs] ADD COLUMN [DataSyncedAtUtc] TEXT NULL;
