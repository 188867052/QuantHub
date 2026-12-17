-- 一次性结构升级：百度网盘链接增加「是否已失效 / 手动检测结果」字段。
-- SQLite 不支持 ADD COLUMN IF NOT EXISTS，补列只做一次，由 __MigrationLogs 记录执行状态；
-- 全新数据库由 Tables/BaiduPanLinks.sql 建表后同样由本脚本补列。
-- CheckStatus: valid(可打开) / invalid(已失效) / unknown(无法确定)，NULL 表示尚未检测。
ALTER TABLE [BaiduPanLinks] ADD COLUMN [IsInvalid] INTEGER NOT NULL DEFAULT 0;
ALTER TABLE [BaiduPanLinks] ADD COLUMN [CheckStatus] TEXT NULL;
ALTER TABLE [BaiduPanLinks] ADD COLUMN [CheckMessage] TEXT NULL;
ALTER TABLE [BaiduPanLinks] ADD COLUMN [CheckHttpStatus] INTEGER NULL;
ALTER TABLE [BaiduPanLinks] ADD COLUMN [LastCheckedAtUtc] TEXT NULL;
