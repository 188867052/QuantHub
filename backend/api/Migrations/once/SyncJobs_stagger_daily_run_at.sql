-- 旧版本所有同步任务初始调度时间都是 02:00(UTC)，会在同一分钟集中触发。
-- 这里把仍为旧默认值的任务按 Id 顺序每 10 分钟错开一次（02:00、02:10、02:20 …）。
-- NextRunAtUtc 置空，由启动时的 SyncJobSeeder 按新的 DailyRunAt 重新计算。
UPDATE [SyncJobs]
SET [DailyRunAt] = (
        SELECT strftime('%H:%M', time('2000-01-01 02:00:00', '+' || ((rn - 1) * 10) || ' minutes'))
        FROM (
            SELECT [Id], ROW_NUMBER() OVER (ORDER BY [Id]) AS rn
            FROM [SyncJobs]
            WHERE [DailyRunAt] = '02:00'
        ) AS ordered
        WHERE ordered.[Id] = [SyncJobs].[Id]
    ),
    [NextRunAtUtc] = NULL,
    [UpdatedAtUtc] = strftime('%Y-%m-%d %H:%M:%S', 'now')
WHERE [DailyRunAt] = '02:00';
