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
    [CopyCount] INTEGER NOT NULL DEFAULT 0,
    [LastCopiedAtUtc] TEXT NULL,
    [CreatedAtUtc] TEXT NOT NULL,
    [UpdatedAtUtc] TEXT NOT NULL,
    [CreatedByEmail] TEXT NULL
);

CREATE INDEX IF NOT EXISTS [IX_BaiduPanLinks_Enabled_Sort] ON [BaiduPanLinks] ([IsEnabled], [SortOrder], [Id]);
CREATE INDEX IF NOT EXISTS [IX_BaiduPanLinks_Category] ON [BaiduPanLinks] ([Category]);
CREATE INDEX IF NOT EXISTS [IX_BaiduPanLinks_UpdatedAtUtc] ON [BaiduPanLinks] ([UpdatedAtUtc]);
