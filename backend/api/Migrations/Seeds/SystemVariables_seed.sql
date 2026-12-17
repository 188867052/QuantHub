-- 系统变量默认值（每次启动强制执行：先 UPDATE 再补缺，确保与脚本中的默认值一致）。
-- 说明：
--   1) 只覆盖下面列出的键，其他变量（如人工配置的 Tushare.Token）不会被改动或删除；
--   2) 若在管理后台手工改了这些键，重启后会被重置为脚本默认值——这是预期行为；
--   3) Tushare.Token 属于敏感凭据，不在脚本中以明文出现，
--      请通过管理后台「系统变量」页面或 deploy/set-system-variables.ps1 配置。

UPDATE [SystemVariables]
SET [VariableValue] = 'https://api.886018.xyz',
    [ValueType] = 'string',
    [Description] = 'Tushare 接口地址（自建代理）',
    [IsSecret] = 0,
    [UpdatedAtUtc] = datetime('now')
WHERE [VariableName] = 'Tushare.BaseUrl';

INSERT INTO [SystemVariables] ([VariableName], [VariableValue], [ValueType], [Description], [IsSecret], [UpdatedAtUtc])
SELECT 'Tushare.BaseUrl', 'https://api.886018.xyz', 'string', 'Tushare 接口地址（自建代理）', 0, datetime('now')
WHERE NOT EXISTS (SELECT 1 FROM [SystemVariables] WHERE [VariableName] = 'Tushare.BaseUrl');

UPDATE [SystemVariables]
SET [VariableValue] = '60',
    [ValueType] = 'int',
    [Description] = 'Tushare 请求超时（秒）',
    [IsSecret] = 0,
    [UpdatedAtUtc] = datetime('now')
WHERE [VariableName] = 'Tushare.TimeoutSeconds';

INSERT INTO [SystemVariables] ([VariableName], [VariableValue], [ValueType], [Description], [IsSecret], [UpdatedAtUtc])
SELECT 'Tushare.TimeoutSeconds', '60', 'int', 'Tushare 请求超时（秒）', 0, datetime('now')
WHERE NOT EXISTS (SELECT 1 FROM [SystemVariables] WHERE [VariableName] = 'Tushare.TimeoutSeconds');

UPDATE [SystemVariables]
SET [VariableValue] = '6000',
    [ValueType] = 'int',
    [Description] = 'Tushare 单页拉取条数',
    [IsSecret] = 0,
    [UpdatedAtUtc] = datetime('now')
WHERE [VariableName] = 'Tushare.PageLimit';

INSERT INTO [SystemVariables] ([VariableName], [VariableValue], [ValueType], [Description], [IsSecret], [UpdatedAtUtc])
SELECT 'Tushare.PageLimit', '6000', 'int', 'Tushare 单页拉取条数', 0, datetime('now')
WHERE NOT EXISTS (SELECT 1 FROM [SystemVariables] WHERE [VariableName] = 'Tushare.PageLimit');

-- 默认保留演示登录入口；仅首次创建，后台修改后重启不覆盖。
INSERT INTO [SystemVariables] ([VariableName], [VariableValue], [ValueType], [Description], [IsSecret], [UpdatedAtUtc])
SELECT 'DemoAccount.OneClickLoginEnabled', 'true', 'bool', '是否允许在登录页一键登录演示账户', 0, datetime('now')
WHERE NOT EXISTS (SELECT 1 FROM [SystemVariables] WHERE [VariableName] = 'DemoAccount.OneClickLoginEnabled');
