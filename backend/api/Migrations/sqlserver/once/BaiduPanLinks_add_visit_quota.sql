-- SQL Server 一次性结构升级：百度网盘链接增加访问人数配额字段。
IF COL_LENGTH(N'dbo.BaiduPanLinks', N'VisitLimit') IS NULL
    ALTER TABLE [dbo].[BaiduPanLinks] ADD [VisitLimit] int NOT NULL CONSTRAINT [DF_BaiduPanLinks_VisitLimit] DEFAULT 0;

IF COL_LENGTH(N'dbo.BaiduPanLinks', N'VisitCount') IS NULL
    ALTER TABLE [dbo].[BaiduPanLinks] ADD [VisitCount] int NOT NULL CONSTRAINT [DF_BaiduPanLinks_VisitCount] DEFAULT 0;

IF COL_LENGTH(N'dbo.BaiduPanLinks', N'LastVisitedAtUtc') IS NULL
    ALTER TABLE [dbo].[BaiduPanLinks] ADD [LastVisitedAtUtc] datetimeoffset NULL;
