// 管理后台导航的单一数据源。
// 侧边栏用它生成分组菜单，概览页用它生成模块卡片，避免两处各自维护菜单项和权限判断。
// icon 为图标名（见 admin-layout.jsx 的 NAV_ICONS），desc 为概览页卡片描述。

export const ADMIN_PERMISSIONS = [
  "roles.manage", "users.manage", "tickets.manage", "orders.manage",
  "products.manage", "logs.manage", "system.monitor", "sync.manage",
  "system.variables.manage", "releases.view", "netdisk.manage", "database.view",
  "client-tokens.manage"
];

export const NAV_GROUPS = [
  { key: "overview", label: "概览", icon: "overview", to: "/admin" },
  {
    key: "access", label: "用户与权限", icon: "roles",
    items: [
      { to: "/admin/roles", label: "角色与权限", icon: "roles", perm: "roles.manage", desc: "管理角色及其权限分配。" },
      { to: "/admin/users", label: "用户角色", icon: "users", perm: "users.manage", desc: "为用户分配或移除角色。" },
      { to: "/admin/logins", label: "用户登录记录", icon: "logins", perm: "logs.manage", desc: "检索成功与失败的用户登录尝试。" },
      { to: "/admin/client-tokens", label: "客户 Token 管理", icon: "tokens", perm: "client-tokens.manage", desc: "审批试用申请、管理客户 API token 与调用统计。" }
    ]
  },
  {
    key: "business", label: "业务管理", icon: "orders",
    items: [
      { to: "/admin/tickets", label: "客户工单", icon: "tickets", perm: "tickets.manage", desc: "查看并处理客户工单。" },
      { to: "/admin/orders", label: "订单管理", icon: "orders", perm: "orders.manage", desc: "查看全部客户订单。" },
      { to: "/admin/products", label: "商品管理", icon: "products", perm: "products.manage", desc: "配置在售商品、价格与上下架。" },
      { to: "/admin/netdisk", label: "网盘链接管理", icon: "netdisk", perm: "netdisk.manage", desc: "维护百度网盘分享链接并检测有效性。" }
    ]
  },
  {
    key: "data-ops", label: "数据运维", icon: "sync",
    items: [
      { to: "/admin/sync", label: "数据同步", icon: "sync", perm: "sync.manage", desc: "查看数据同步任务与执行记录。" },
      { to: "/admin/data-monitor", label: "数据监控", icon: "monitor", perm: "sync.manage", desc: "按数据集查看同步数据样本。" },
      { to: "/admin/system", label: "系统监控", icon: "system", perm: "system.monitor", desc: "查看 CPU、内存、网络占用与数据库大小。" },
      { to: "/admin/database", label: "数据库浏览", icon: "database", perm: "database.view", desc: "只读查看各数据表内容，支持分页与搜索。" },
      { to: "/admin/api-tests", label: "API 一键测试", icon: "api", perm: "system.monitor", desc: "一键检测已注册 API 的可用性。" }
    ]
  },
  {
    key: "logs", label: "日志与统计", icon: "logs",
    items: [
      { to: "/admin/logs", label: "API 日志", icon: "logs", perm: "logs.manage", desc: "查看、检索与清理 API 调用日志。" },
      { to: "/admin/performance", label: "响应速度统计", icon: "monitor", perm: "logs.manage", desc: "按接口查看 P50/P95/P99 耗时，定位需要优化的页面。" },
      { to: "/admin/data-api-usage", label: "客户 API 统计", icon: "logs", perm: "logs.manage", desc: "查看客户调用数据 API 的次数与配额。" },
      { to: "/admin/releases", label: "Release 记录", icon: "releases", perm: "releases.view", desc: "按批次查看每次发布执行的脚本与结果。" }
    ]
  },
  {
    key: "settings", label: "系统设置", icon: "system",
    items: [
      { to: "/admin/variables", label: "系统变量", icon: "variables", perm: "system.variables.manage", desc: "配置系统运行参数。" },
      { to: "/admin/tokens", label: "Token 管理", icon: "tokens", perm: "system.variables.manage", desc: "查看并管理 API Token。" }
    ]
  }
];

/** 是否具备打开管理后台的任意权限。 */
export const canOpenAdminConsole = (hasPermission) => ADMIN_PERMISSIONS.some((permission) => hasPermission(permission));

// 购买功能关闭时需要隐藏的后台菜单项。
const PURCHASE_NAV_ITEMS = new Set(["/admin/orders", "/admin/products", "/admin/prices"]);

/** 按权限与购买开关过滤导航分组，返回含可见子项的分组（概览始终保留）。 */
export const filterNavGroups = (hasPermission, purchaseEnabled = true) => NAV_GROUPS
  .map((group) => group.items
    ? {
        ...group,
        items: group.items.filter((item) =>
          hasPermission(item.perm) && (purchaseEnabled || !PURCHASE_NAV_ITEMS.has(item.to)))
      }
    : group)
  .filter((group) => !group.items || group.items.length > 0);

export const isActivePath = (pathname, to) => pathname === to || pathname.startsWith(`${to}/`);
