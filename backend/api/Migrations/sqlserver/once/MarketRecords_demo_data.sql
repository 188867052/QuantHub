INSERT INTO [dbo].[MarketRecords] ([DataSetSlug], [Symbol], [TradeDate], [Open], [High], [Low], [Close], [Volume], [Amount])
SELECT source.[DataSetSlug], source.[Symbol], source.[TradeDate], source.[Open], source.[High], source.[Low], source.[Close], source.[Volume], source.[Amount]
FROM (VALUES
    (N'cn-daily', N'600519.SH', CONVERT(date, '2025-12-08'), CONVERT(decimal(18,4), 1410.00), CONVERT(decimal(18,4), 1438.60), CONVERT(decimal(18,4), 1404.20), CONVERT(decimal(18,4), 1426.50), CONVERT(bigint, 2281400), CONVERT(decimal(20,2), 3259200000)),
    (N'cn-daily', N'600519.SH', CONVERT(date, '2025-12-09'), CONVERT(decimal(18,4), 1425.00), CONVERT(decimal(18,4), 1441.00), CONVERT(decimal(18,4), 1418.00), CONVERT(decimal(18,4), 1432.00), CONVERT(bigint, 1930200), CONVERT(decimal(20,2), 2763110000)),
    (N'cn-daily', N'600519.SH', CONVERT(date, '2025-12-10'), CONVERT(decimal(18,4), 1435.00), CONVERT(decimal(18,4), 1448.80), CONVERT(decimal(18,4), 1426.10), CONVERT(decimal(18,4), 1440.20), CONVERT(bigint, 1854000), CONVERT(decimal(20,2), 2667100000)),
    (N'cn-daily', N'600519.SH', CONVERT(date, '2025-12-11'), CONVERT(decimal(18,4), 1439.00), CONVERT(decimal(18,4), 1452.00), CONVERT(decimal(18,4), 1430.00), CONVERT(decimal(18,4), 1445.80), CONVERT(bigint, 1710600), CONVERT(decimal(20,2), 2471030000)),
    (N'cn-daily', N'600519.SH', CONVERT(date, '2025-12-12'), CONVERT(decimal(18,4), 1447.00), CONVERT(decimal(18,4), 1458.20), CONVERT(decimal(18,4), 1438.60), CONVERT(decimal(18,4), 1452.00), CONVERT(bigint, 1648000), CONVERT(decimal(20,2), 2394600000)),
    (N'cn-index', N'000300.SH', CONVERT(date, '2025-12-12'), CONVERT(decimal(18,4), 4622.50), CONVERT(decimal(18,4), 4655.21), CONVERT(decimal(18,4), 4608.80), CONVERT(decimal(18,4), 4642.10), CONVERT(bigint, 183470000), CONVERT(decimal(20,2), 395230000000))
) AS source ([DataSetSlug], [Symbol], [TradeDate], [Open], [High], [Low], [Close], [Volume], [Amount])
WHERE NOT EXISTS (
    SELECT 1
    FROM [dbo].[MarketRecords] target
    WHERE target.[DataSetSlug] = source.[DataSetSlug]
      AND target.[Symbol] = source.[Symbol]
      AND target.[TradeDate] = source.[TradeDate]
);
