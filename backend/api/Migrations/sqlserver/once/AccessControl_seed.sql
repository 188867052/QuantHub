INSERT INTO [dbo].[Roles] ([RoleKey], [DisplayName], [Description])
SELECT N'admin', N'管理员', N'可管理用户、角色、权限和工单。'
WHERE NOT EXISTS (SELECT 1 FROM [dbo].[Roles] WHERE [RoleKey] = N'admin');

INSERT INTO [dbo].[Roles] ([RoleKey], [DisplayName], [Description])
SELECT N'support', N'客服', N'可查看并处理客户工单。'
WHERE NOT EXISTS (SELECT 1 FROM [dbo].[Roles] WHERE [RoleKey] = N'support');

INSERT INTO [dbo].[Roles] ([RoleKey], [DisplayName], [Description])
SELECT N'user', N'普通用户', N'可提交工单并查看自己的工单。'
WHERE NOT EXISTS (SELECT 1 FROM [dbo].[Roles] WHERE [RoleKey] = N'user');

INSERT INTO [dbo].[Permissions] ([PermissionKey], [DisplayName], [Description])
SELECT N'roles.manage', N'角色与权限管理', N'创建角色并配置角色权限。'
WHERE NOT EXISTS (SELECT 1 FROM [dbo].[Permissions] WHERE [PermissionKey] = N'roles.manage');

INSERT INTO [dbo].[Permissions] ([PermissionKey], [DisplayName], [Description])
SELECT N'users.manage', N'用户角色管理', N'为用户分配或移除角色。'
WHERE NOT EXISTS (SELECT 1 FROM [dbo].[Permissions] WHERE [PermissionKey] = N'users.manage');

INSERT INTO [dbo].[Permissions] ([PermissionKey], [DisplayName], [Description])
SELECT N'tickets.manage', N'工单管理', N'查看并处理所有客户工单。'
WHERE NOT EXISTS (SELECT 1 FROM [dbo].[Permissions] WHERE [PermissionKey] = N'tickets.manage');

INSERT INTO [dbo].[Permissions] ([PermissionKey], [DisplayName], [Description])
SELECT N'tickets.create', N'提交工单', N'提交定制数据或客服工单。'
WHERE NOT EXISTS (SELECT 1 FROM [dbo].[Permissions] WHERE [PermissionKey] = N'tickets.create');

INSERT INTO [dbo].[Permissions] ([PermissionKey], [DisplayName], [Description])
SELECT N'tickets.read.mine', N'查看本人工单', N'查看本人提交的工单。'
WHERE NOT EXISTS (SELECT 1 FROM [dbo].[Permissions] WHERE [PermissionKey] = N'tickets.read.mine');
