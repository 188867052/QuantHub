-- SQL Server 一次性结构升级：百度网盘链接增加「是否已失效 / 手动检测结果」字段。
-- CheckStatus: valid(可打开) / invalid(已失效) / unknown(无法确定)，NULL 表示尚未检测。
IF COL_LENGTH(N'dbo.BaiduPanLinks', N'IsInvalid') IS NULL
    ALTER TABLE [dbo].[BaiduPanLinks] ADD [IsInvalid] bit NOT NULL CONSTRAINT [DF_BaiduPanLinks_IsInvalid] DEFAULT 0;

IF COL_LENGTH(N'dbo.BaiduPanLinks', N'CheckStatus') IS NULL
    ALTER TABLE [dbo].[BaiduPanLinks] ADD [CheckStatus] nvarchar(16) NULL;

IF COL_LENGTH(N'dbo.BaiduPanLinks', N'CheckMessage') IS NULL
    ALTER TABLE [dbo].[BaiduPanLinks] ADD [CheckMessage] nvarchar(500) NULL;

IF COL_LENGTH(N'dbo.BaiduPanLinks', N'CheckHttpStatus') IS NULL
    ALTER TABLE [dbo].[BaiduPanLinks] ADD [CheckHttpStatus] int NULL;

IF COL_LENGTH(N'dbo.BaiduPanLinks', N'LastCheckedAtUtc') IS NULL
    ALTER TABLE [dbo].[BaiduPanLinks] ADD [LastCheckedAtUtc] datetimeoffset NULL;
