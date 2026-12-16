-- 演示账户：demo@quantfold.dev / QuantFold2026
-- 仅用于公开演示，不包含真实数据权限。
-- 不 DELETE Users：该用户可能有运行时订单/工单，按邮箱 upsert 对齐。
IF NOT EXISTS (SELECT 1 FROM [dbo].[Users] WHERE [Email] = N'demo@quantfold.dev')
BEGIN
    INSERT INTO [dbo].[Users] ([Email], [PasswordHash], [CreatedAtUtc])
    VALUES (N'demo@quantfold.dev', N'v1.OEh2Qnc8Cn3YrO86F4+WYw==.cznHIp8gAiGXirnSuyeaKDWZLCwZrIVnRPDPTz4TinE=', SYSDATETIME());
END;
