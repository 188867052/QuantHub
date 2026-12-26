-- 旧版本所有同步任务初始调度时间都是 02:00(UTC)，会在同一分钟集中触发。
-- 这里把仍为旧默认值的任务按 Id 顺序每 10 分钟错开一次（02:00、02:10、02:20 …）。
-- NextRunAtUtc 置空，由启动时的 SyncJobSeeder 按新的 DailyRunAt 重新计算。
WITH ordered AS (
    SELECT [Id], ROW_NUMBER() OVER (ORDER BY [Id]) AS rn
    FROM [dbo].[SyncJobs]
    WHERE [DailyRunAt] = N'02:00'
)
UPDATE s
SET [DailyRunAt] = RIGHT(N'0' + CAST((2 + (((o.rn - 1) * 10) / 60)) % 24 AS nvarchar(2)), 2)
                 + N':' + RIGHT(N'0' + CAST((((o.rn - 1) * 10) % 60) AS nvarchar(2)), 2),
    [NextRunAtUtc] = NULL,
    [UpdatedAtUtc] = CONVERT(nvarchar(40), SYSUTCDATETIME(), 120)
FROM [dbo].[SyncJobs] s
JOIN ordered o ON o.[Id] = s.[Id]
WHERE s.[DailyRunAt] = N'02:00';
