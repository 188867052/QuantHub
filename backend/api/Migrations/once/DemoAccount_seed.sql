-- 演示账户：demo@quantfold.dev / QuantFold2026
-- 仅用于公开演示，不包含真实数据权限。
INSERT INTO [Users] ([Email], [PasswordHash], [CreatedAtUtc])
SELECT 'demo@quantfold.dev', 'v1.OEh2Qnc8Cn3YrO86F4+WYw==.cznHIp8gAiGXirnSuyeaKDWZLCwZrIVnRPDPTz4TinE=', '2026-12-16T00:00:00+00:00'
WHERE NOT EXISTS (SELECT 1 FROM [Users] WHERE [Email] = 'demo@quantfold.dev');
