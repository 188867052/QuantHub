INSERT INTO [MarketRecords] (
    [Id], [DataSetSlug], [Symbol], [TradeDate], [Open], [High], [Low], [Close], [Volume], [Amount]
) VALUES
    (1, 'cn-daily', '600519.SH', '2025-12-08', '1410.00', '1438.60', '1404.20', '1426.50', 2281400, '3259200000.00'),
    (2, 'cn-daily', '600519.SH', '2025-12-09', '1425.00', '1441.00', '1418.00', '1432.00', 1930200, '2763110000.00'),
    (3, 'cn-daily', '600519.SH', '2025-12-10', '1435.00', '1448.80', '1426.10', '1440.20', 1854000, '2667100000.00'),
    (4, 'cn-daily', '600519.SH', '2025-12-11', '1439.00', '1452.00', '1430.00', '1445.80', 1710600, '2471030000.00'),
    (5, 'cn-daily', '600519.SH', '2025-12-12', '1447.00', '1458.20', '1438.60', '1452.00', 1648000, '2394600000.00'),
    (6, 'cn-index', '000300.SH', '2025-12-12', '4622.50', '4655.21', '4608.80', '4642.10', 183470000, '395230000000.00')
ON CONFLICT ([Id]) DO UPDATE SET
    [DataSetSlug] = excluded.[DataSetSlug],
    [Symbol] = excluded.[Symbol],
    [TradeDate] = excluded.[TradeDate],
    [Open] = excluded.[Open],
    [High] = excluded.[High],
    [Low] = excluded.[Low],
    [Close] = excluded.[Close],
    [Volume] = excluded.[Volume],
    [Amount] = excluded.[Amount];
