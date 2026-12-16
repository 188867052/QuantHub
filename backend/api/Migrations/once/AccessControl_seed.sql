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

INSERT INTO [UserRoles] ([UserId], [RoleKey])
SELECT [Users].[Id], 'user' FROM [Users]
WHERE NOT EXISTS (
    SELECT 1 FROM [UserRoles]
    WHERE [UserRoles].[UserId] = [Users].[Id] AND [UserRoles].[RoleKey] = 'user'
);
