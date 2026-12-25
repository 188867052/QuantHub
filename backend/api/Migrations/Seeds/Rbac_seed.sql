-- 每次启动执行：清理后重插 RBAC 引用数据（角色 / 权限 / 角色-权限映射）。
-- 注意：不 DELETE Roles / Permissions，因为 UserRoles 对 Roles 是 ON DELETE CASCADE，
-- 删角色会级联清掉所有用户授权（含管理员）。这里只清理映射表 RolePermissions，
-- 角色与权限用 upsert 对齐。
DELETE FROM [RolePermissions];

INSERT INTO [Roles] ([RoleKey], [DisplayName], [Description])
SELECT N'admin', N'管理员', N'可管理用户、角色、权限和工单。'
WHERE NOT EXISTS (SELECT 1 FROM [Roles] WHERE [RoleKey] = N'admin');

INSERT INTO [Roles] ([RoleKey], [DisplayName], [Description])
SELECT N'support', N'客服', N'可查看并处理客户工单。'
WHERE NOT EXISTS (SELECT 1 FROM [Roles] WHERE [RoleKey] = N'support');

INSERT INTO [Roles] ([RoleKey], [DisplayName], [Description])
SELECT N'user', N'普通用户', N'可提交工单并查看自己的工单。'
WHERE NOT EXISTS (SELECT 1 FROM [Roles] WHERE [RoleKey] = N'user');

INSERT INTO [Permissions] ([PermissionKey], [DisplayName], [Description])
SELECT N'roles.manage', N'角色与权限管理', N'创建角色并配置角色权限。'
WHERE NOT EXISTS (SELECT 1 FROM [Permissions] WHERE [PermissionKey] = N'roles.manage');

INSERT INTO [Permissions] ([PermissionKey], [DisplayName], [Description])
SELECT N'users.manage', N'用户角色管理', N'为用户分配或移除角色。'
WHERE NOT EXISTS (SELECT 1 FROM [Permissions] WHERE [PermissionKey] = N'users.manage');

INSERT INTO [Permissions] ([PermissionKey], [DisplayName], [Description])
SELECT N'tickets.manage', N'工单管理', N'查看并处理所有客户工单。'
WHERE NOT EXISTS (SELECT 1 FROM [Permissions] WHERE [PermissionKey] = N'tickets.manage');

INSERT INTO [Permissions] ([PermissionKey], [DisplayName], [Description])
SELECT N'tickets.create', N'提交工单', N'提交定制数据或客服工单。'
WHERE NOT EXISTS (SELECT 1 FROM [Permissions] WHERE [PermissionKey] = N'tickets.create');

INSERT INTO [Permissions] ([PermissionKey], [DisplayName], [Description])
SELECT N'tickets.read.mine', N'查看本人工单', N'查看本人提交的工单。'
WHERE NOT EXISTS (SELECT 1 FROM [Permissions] WHERE [PermissionKey] = N'tickets.read.mine');

INSERT INTO [Permissions] ([PermissionKey], [DisplayName], [Description])
SELECT N'orders.manage', N'订单管理', N'查看所有客户订单。'
WHERE NOT EXISTS (SELECT 1 FROM [Permissions] WHERE [PermissionKey] = N'orders.manage');

INSERT INTO [Permissions] ([PermissionKey], [DisplayName], [Description])
SELECT N'logs.manage', N'API 日志管理', N'查看、检索与清理 API 调用日志。'
WHERE NOT EXISTS (SELECT 1 FROM [Permissions] WHERE [PermissionKey] = N'logs.manage');

INSERT INTO [Permissions] ([PermissionKey], [DisplayName], [Description])
SELECT N'system.monitor', N'系统监控', N'查看服务器 CPU、内存、网络与数据库文件占用。'
WHERE NOT EXISTS (SELECT 1 FROM [Permissions] WHERE [PermissionKey] = N'system.monitor');

INSERT INTO [Permissions] ([PermissionKey], [DisplayName], [Description])
SELECT N'sync.manage', N'数据同步管理', N'查看接口同步状态、运行日志，手动触发与重试同步任务。'
WHERE NOT EXISTS (SELECT 1 FROM [Permissions] WHERE [PermissionKey] = N'sync.manage');

INSERT INTO [Permissions] ([PermissionKey], [DisplayName], [Description])
SELECT N'system.variables.manage', N'系统变量管理', N'维护系统变量（接口地址、凭据等运行时配置）。'
WHERE NOT EXISTS (SELECT 1 FROM [Permissions] WHERE [PermissionKey] = N'system.variables.manage');

INSERT INTO [Permissions] ([PermissionKey], [DisplayName], [Description])
SELECT N'releases.view', N'Release 执行记录', N'查看每次 release 执行的 SQL 脚本记录与批次结果。'
WHERE NOT EXISTS (SELECT 1 FROM [Permissions] WHERE [PermissionKey] = N'releases.view');

INSERT INTO [Permissions] ([PermissionKey], [DisplayName], [Description])
SELECT N'netdisk.manage', N'百度网盘链接管理', N'维护百度网盘分享链接、提取码、分类、有效期与上下架状态。'
WHERE NOT EXISTS (SELECT 1 FROM [Permissions] WHERE [PermissionKey] = N'netdisk.manage');

INSERT INTO [Permissions] ([PermissionKey], [DisplayName], [Description])
SELECT N'prices.manage', N'价格管理', N'配置商品与套餐的售价、原价与上架状态。'
WHERE NOT EXISTS (SELECT 1 FROM [Permissions] WHERE [PermissionKey] = N'prices.manage');

INSERT INTO [Permissions] ([PermissionKey], [DisplayName], [Description])
SELECT N'products.manage', N'商品管理', N'维护商品目录：新增、编辑、删除商品及上架下架。'
WHERE NOT EXISTS (SELECT 1 FROM [Permissions] WHERE [PermissionKey] = N'products.manage');

INSERT INTO [Permissions] ([PermissionKey], [DisplayName], [Description])
SELECT N'database.view', N'数据库浏览', N'只读查看数据库各数据表的内容（分页、搜索，敏感字段脱敏）。'
WHERE NOT EXISTS (SELECT 1 FROM [Permissions] WHERE [PermissionKey] = N'database.view');

INSERT INTO [Permissions] ([PermissionKey], [DisplayName], [Description])
SELECT N'client-tokens.manage', N'客户 Token 管理', N'审批试用申请、管理客户 API token、查看调用统计与到期时间。'
WHERE NOT EXISTS (SELECT 1 FROM [Permissions] WHERE [PermissionKey] = N'client-tokens.manage');

-- admin 拥有全部权限（含后续新增的 orders.manage / logs.manage / system.monitor）
INSERT INTO [RolePermissions] ([RoleKey], [PermissionKey])
SELECT N'admin', [PermissionKey] FROM [Permissions]
WHERE NOT EXISTS (
    SELECT 1 FROM [RolePermissions] WHERE [RoleKey] = N'admin' AND [PermissionKey] = [Permissions].[PermissionKey]
);

INSERT INTO [RolePermissions] ([RoleKey], [PermissionKey])
SELECT N'support', N'tickets.manage'
WHERE NOT EXISTS (SELECT 1 FROM [RolePermissions] WHERE [RoleKey] = N'support' AND [PermissionKey] = N'tickets.manage');

INSERT INTO [RolePermissions] ([RoleKey], [PermissionKey])
SELECT N'user', N'tickets.create'
WHERE NOT EXISTS (SELECT 1 FROM [RolePermissions] WHERE [RoleKey] = N'user' AND [PermissionKey] = N'tickets.create');

INSERT INTO [RolePermissions] ([RoleKey], [PermissionKey])
SELECT N'user', N'tickets.read.mine'
WHERE NOT EXISTS (SELECT 1 FROM [RolePermissions] WHERE [RoleKey] = N'user' AND [PermissionKey] = N'tickets.read.mine');
