-- 每次启动执行：清理后重插 RBAC 引用数据（角色 / 权限 / 角色-权限映射）。
-- 注意：不 DELETE Roles / Permissions，因为 UserRoles 对 Roles 是 ON DELETE CASCADE，
-- 删角色会级联清掉所有用户授权（含管理员）。这里只清理映射表 RolePermissions，
-- 角色与权限用 upsert 对齐。
DELETE FROM [RolePermissions];

INSERT INTO [Roles] ([RoleKey], [DisplayName], [Description])
SELECT 'admin', '管理员', '可管理用户、角色、权限和工单。'
WHERE NOT EXISTS (SELECT 1 FROM [Roles] WHERE [RoleKey] = 'admin');

INSERT INTO [Roles] ([RoleKey], [DisplayName], [Description])
SELECT 'support', '客服', '可查看并处理客户工单。'
WHERE NOT EXISTS (SELECT 1 FROM [Roles] WHERE [RoleKey] = 'support');

INSERT INTO [Roles] ([RoleKey], [DisplayName], [Description])
SELECT 'user', '普通用户', '可提交工单并查看自己的工单。'
WHERE NOT EXISTS (SELECT 1 FROM [Roles] WHERE [RoleKey] = 'user');

INSERT INTO [Permissions] ([PermissionKey], [DisplayName], [Description])
SELECT 'roles.manage', '角色与权限管理', '创建角色并配置角色权限。'
WHERE NOT EXISTS (SELECT 1 FROM [Permissions] WHERE [PermissionKey] = 'roles.manage');

INSERT INTO [Permissions] ([PermissionKey], [DisplayName], [Description])
SELECT 'users.manage', '用户角色管理', '为用户分配或移除角色。'
WHERE NOT EXISTS (SELECT 1 FROM [Permissions] WHERE [PermissionKey] = 'users.manage');

INSERT INTO [Permissions] ([PermissionKey], [DisplayName], [Description])
SELECT 'tickets.manage', '工单管理', '查看并处理所有客户工单。'
WHERE NOT EXISTS (SELECT 1 FROM [Permissions] WHERE [PermissionKey] = 'tickets.manage');

INSERT INTO [Permissions] ([PermissionKey], [DisplayName], [Description])
SELECT 'tickets.create', '提交工单', '提交定制数据或客服工单。'
WHERE NOT EXISTS (SELECT 1 FROM [Permissions] WHERE [PermissionKey] = 'tickets.create');

INSERT INTO [Permissions] ([PermissionKey], [DisplayName], [Description])
SELECT 'tickets.read.mine', '查看本人工单', '查看本人提交的工单。'
WHERE NOT EXISTS (SELECT 1 FROM [Permissions] WHERE [PermissionKey] = 'tickets.read.mine');

INSERT INTO [Permissions] ([PermissionKey], [DisplayName], [Description])
SELECT 'orders.manage', '订单管理', '查看所有客户订单。'
WHERE NOT EXISTS (SELECT 1 FROM [Permissions] WHERE [PermissionKey] = 'orders.manage');

INSERT INTO [Permissions] ([PermissionKey], [DisplayName], [Description])
SELECT 'logs.manage', 'API 日志管理', '查看、检索与清理 API 调用日志。'
WHERE NOT EXISTS (SELECT 1 FROM [Permissions] WHERE [PermissionKey] = 'logs.manage');

INSERT INTO [Permissions] ([PermissionKey], [DisplayName], [Description])
SELECT 'system.monitor', '系统监控', '查看服务器 CPU、内存、网络与数据库文件占用。'
WHERE NOT EXISTS (SELECT 1 FROM [Permissions] WHERE [PermissionKey] = 'system.monitor');

INSERT INTO [Permissions] ([PermissionKey], [DisplayName], [Description])
SELECT 'sync.manage', '数据同步管理', '查看接口同步状态、运行日志，手动触发与重试同步任务。'
WHERE NOT EXISTS (SELECT 1 FROM [Permissions] WHERE [PermissionKey] = 'sync.manage');

INSERT INTO [Permissions] ([PermissionKey], [DisplayName], [Description])
SELECT 'system.variables.manage', '系统变量管理', '维护系统变量（接口地址、凭据等运行时配置）。'
WHERE NOT EXISTS (SELECT 1 FROM [Permissions] WHERE [PermissionKey] = 'system.variables.manage');

INSERT INTO [Permissions] ([PermissionKey], [DisplayName], [Description])
SELECT 'releases.view', 'Release 执行记录', '查看每次 release 执行的 SQL 脚本记录与批次结果。'
WHERE NOT EXISTS (SELECT 1 FROM [Permissions] WHERE [PermissionKey] = 'releases.view');

INSERT INTO [Permissions] ([PermissionKey], [DisplayName], [Description])
SELECT 'netdisk.manage', '百度网盘链接管理', '维护百度网盘分享链接、提取码、分类、有效期与上下架状态。'
WHERE NOT EXISTS (SELECT 1 FROM [Permissions] WHERE [PermissionKey] = 'netdisk.manage');

INSERT INTO [Permissions] ([PermissionKey], [DisplayName], [Description])
SELECT 'prices.manage', '价格管理', '配置商品与套餐的售价、原价与上架状态。'
WHERE NOT EXISTS (SELECT 1 FROM [Permissions] WHERE [PermissionKey] = 'prices.manage');

INSERT INTO [Permissions] ([PermissionKey], [DisplayName], [Description])
SELECT 'products.manage', '商品管理', '维护商品目录：新增、编辑、删除商品及上架下架。'
WHERE NOT EXISTS (SELECT 1 FROM [Permissions] WHERE [PermissionKey] = 'products.manage');

INSERT INTO [Permissions] ([PermissionKey], [DisplayName], [Description])
SELECT 'database.view', '数据库浏览', '只读查看数据库各数据表的内容（分页、搜索，敏感字段脱敏）。'
WHERE NOT EXISTS (SELECT 1 FROM [Permissions] WHERE [PermissionKey] = 'database.view');

INSERT INTO [Permissions] ([PermissionKey], [DisplayName], [Description])
SELECT 'client-tokens.manage', '客户 Token 管理', '审批试用申请、管理客户 API token、查看调用统计与到期时间。'
WHERE NOT EXISTS (SELECT 1 FROM [Permissions] WHERE [PermissionKey] = 'client-tokens.manage');

-- admin 拥有全部权限（含后续新增的 orders.manage / logs.manage / system.monitor）
INSERT INTO [RolePermissions] ([RoleKey], [PermissionKey])
SELECT 'admin', [PermissionKey] FROM [Permissions]
WHERE NOT EXISTS (
    SELECT 1 FROM [RolePermissions] WHERE [RoleKey] = 'admin' AND [PermissionKey] = [Permissions].[PermissionKey]
);

INSERT INTO [RolePermissions] ([RoleKey], [PermissionKey])
SELECT 'support', 'tickets.manage'
WHERE NOT EXISTS (SELECT 1 FROM [RolePermissions] WHERE [RoleKey] = 'support' AND [PermissionKey] = 'tickets.manage');

INSERT INTO [RolePermissions] ([RoleKey], [PermissionKey])
SELECT 'user', 'tickets.create'
WHERE NOT EXISTS (SELECT 1 FROM [RolePermissions] WHERE [RoleKey] = 'user' AND [PermissionKey] = 'tickets.create');

INSERT INTO [RolePermissions] ([RoleKey], [PermissionKey])
SELECT 'user', 'tickets.read.mine'
WHERE NOT EXISTS (SELECT 1 FROM [RolePermissions] WHERE [RoleKey] = 'user' AND [PermissionKey] = 'tickets.read.mine');
