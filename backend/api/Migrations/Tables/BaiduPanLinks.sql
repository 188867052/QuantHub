-- 百度网盘分享链接（管理后台维护，每次启动幂等执行）
CREATE TABLE IF NOT EXISTS [BaiduPanLinks] (
    [Id] INTEGER NOT NULL CONSTRAINT [PK_BaiduPanLinks] PRIMARY KEY AUTOINCREMENT,
    [Title] TEXT NOT NULL,
    [Category] TEXT NOT NULL DEFAULT '未分类',
    [ShareUrl] TEXT NOT NULL,
    [ExtractCode] TEXT NULL,
    [Description] TEXT NULL,
    [FileSize] TEXT NULL,
    [IsEnabled] INTEGER NOT NULL DEFAULT 1,
    [SortOrder] INTEGER NOT NULL DEFAULT 0,
    [ExpireAtUtc] TEXT NULL,
    [Remark] TEXT NULL,
    -- 历史遗留列：EF Core 已不再读写，保留以兼容既有库与数据；NOT NULL DEFAULT 0 与线上库一致（QH-44）。
    [CopyCount] INTEGER NOT NULL DEFAULT 0,
    [LastCopiedAtUtc] TEXT NULL,
    [CreatedAtUtc] TEXT NOT NULL,
    [UpdatedAtUtc] TEXT NOT NULL,
    [CreatedByEmail] TEXT NULL,
    [VisitLimit] INTEGER NOT NULL DEFAULT 0,
    [VisitCount] INTEGER NOT NULL DEFAULT 0,
    [LastVisitedAtUtc] TEXT NULL,
    [IsInvalid] INTEGER NOT NULL DEFAULT 0,
    [CheckStatus] TEXT NULL,
    [CheckMessage] TEXT NULL,
    [CheckHttpStatus] INTEGER NULL,
    [LastCheckedAtUtc] TEXT NULL,
    [OfferId] TEXT NULL,
    [CoverageStartYear] INTEGER NULL,
    [CoverageStartMonth] INTEGER NULL,
    [CoverageEndYear] INTEGER NULL,
    [CoverageEndMonth] INTEGER NULL
);

CREATE INDEX IF NOT EXISTS [IX_BaiduPanLinks_Enabled_Sort] ON [BaiduPanLinks] ([IsEnabled], [SortOrder], [Id]);
CREATE INDEX IF NOT EXISTS [IX_BaiduPanLinks_Category] ON [BaiduPanLinks] ([Category]);
CREATE INDEX IF NOT EXISTS [IX_BaiduPanLinks_UpdatedAtUtc] ON [BaiduPanLinks] ([UpdatedAtUtc]);
CREATE INDEX IF NOT EXISTS [IX_BaiduPanLinks_OfferId] ON [BaiduPanLinks] ([OfferId]);
