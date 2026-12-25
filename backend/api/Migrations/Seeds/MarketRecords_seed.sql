-- 演示行情数据：先清理再重插。无其它表引用 MarketRecords，可安全清空。
DELETE FROM [MarketRecords];

SET IDENTITY_INSERT [MarketRecords] ON;
INSERT INTO [MarketRecords] (
    [Id], [DataSetSlug], [Symbol], [TradeDate], [Open], [High], [Low], [Close], [Volume], [Amount]
) VALUES
    (1, N'cn-daily', N'600519.SH', N'2025-12-08', N'1410.00', N'1438.60', N'1404.20', N'1426.50', 2281400, N'3259200000.00'),
    (2, N'cn-daily', N'600519.SH', N'2025-12-09', N'1425.00', N'1441.00', N'1418.00', N'1432.00', 1930200, N'2763110000.00'),
    (3, N'cn-daily', N'600519.SH', N'2025-12-10', N'1435.00', N'1448.80', N'1426.10', N'1440.20', 1854000, N'2667100000.00'),
    (4, N'cn-daily', N'600519.SH', N'2025-12-11', N'1439.00', N'1452.00', N'1430.00', N'1445.80', 1710600, N'2471030000.00'),
    (5, N'cn-daily', N'600519.SH', N'2025-12-12', N'1447.00', N'1458.20', N'1438.60', N'1452.00', 1648000, N'2394600000.00'),
    (6, N'cn-index', N'000300.SH', N'2025-12-12', N'4622.50', N'4655.21', N'4608.80', N'4642.10', 183470000, N'395230000000.00');
SET IDENTITY_INSERT [MarketRecords] OFF;
