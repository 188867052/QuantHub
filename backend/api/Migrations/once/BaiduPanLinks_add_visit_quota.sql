-- 一次性结构升级：百度网盘链接增加「访问人数上限 / 已访问人数」配额字段。
-- SQLite 不支持 ADD COLUMN IF NOT EXISTS，补列只做一次，由 __MigrationLogs 记录执行状态；
-- 全新数据库由 Tables/BaiduPanLinks.sql 建表后同样由本脚本补列。
-- 旧的 CopyCount / LastCopiedAtUtc 列已废弃（有默认值，EF Core 不再读写），保留以免破坏已有数据。
ALTER TABLE [BaiduPanLinks] ADD COLUMN [VisitLimit] INTEGER NOT NULL DEFAULT 0;
ALTER TABLE [BaiduPanLinks] ADD COLUMN [VisitCount] INTEGER NOT NULL DEFAULT 0;
ALTER TABLE [BaiduPanLinks] ADD COLUMN [LastVisitedAtUtc] TEXT NULL;
