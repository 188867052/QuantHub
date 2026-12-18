-- 一次性结构升级：网盘链接关联商品，并记录链接内数据的时间范围（年必填、月可空）。
-- SQLite 不支持 ADD COLUMN IF NOT EXISTS，补列只做一次，由 __MigrationLogs 记录执行状态；
-- 全新数据库由 Tables/BaiduPanLinks.sql 建表后同样由本脚本补列。
-- OfferId 对应 Offers.Id；一个商品可挂多条链接。CoverageStart/EndYear 必填，月份留空表示该年年初 / 年末。
ALTER TABLE [BaiduPanLinks] ADD COLUMN [OfferId] TEXT NULL;
ALTER TABLE [BaiduPanLinks] ADD COLUMN [CoverageStartYear] INTEGER NULL;
ALTER TABLE [BaiduPanLinks] ADD COLUMN [CoverageStartMonth] INTEGER NULL;
ALTER TABLE [BaiduPanLinks] ADD COLUMN [CoverageEndYear] INTEGER NULL;
ALTER TABLE [BaiduPanLinks] ADD COLUMN [CoverageEndMonth] INTEGER NULL;

CREATE INDEX IF NOT EXISTS [IX_BaiduPanLinks_OfferId] ON [BaiduPanLinks] ([OfferId]);
