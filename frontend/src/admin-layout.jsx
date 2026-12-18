import { Link, NavLink, Outlet } from "react-router-dom";
import { useAuth } from "./app-context.jsx";
import { Layout } from "./site-layout.jsx";

const NAV_ICONS = {
  overview: <><rect x="3" y="3" width="7" height="7" rx="1" /><rect x="14" y="3" width="7" height="7" rx="1" /><rect x="3" y="14" width="7" height="7" rx="1" /><rect x="14" y="14" width="7" height="7" rx="1" /></>,
  roles: <><circle cx="9" cy="8" r="3" /><path d="M3.5 20a5.5 5.5 0 0 1 11 0M16 5.5a3 3 0 0 1 0 5.8M17 15a5 5 0 0 1 3.5 4.8" /></>,
  users: <><circle cx="9" cy="8" r="3" /><path d="M3.5 20a5.5 5.5 0 0 1 11 0M16 11a3 3 0 1 0 0-6" /></>,
  tickets: <><path d="M6 3h12l2 3v15H4V6l2-3Z" /><path d="M8 10h8M8 14h8M8 18h5" /></>,
  orders: <><path d="M6 3h9l4 4v14H5V3h1Z" /><path d="M14 3v5h5M8 12h8M8 16h8" /></>,
  products: <><path d="m12 3 9 5-9 5-9-5 9-5Z" /><path d="M3 8v9l9 5 9-5V8M12 13v9" /></>,
  logs: <><path d="M6 3h9l4 4v14H5V3h1Z" /><path d="M14 3v5h5M8 12h8M8 16h8" /></>,
  logins: <><path d="M13 4h6v16h-6M11 8l4 4-4 4M15 12H3" /></>,
  sync: <><path d="M20 7v5h-5M4 17v-5h5" /><path d="M5.5 9A7 7 0 0 1 18 6l2 2M4 16l2 2a7 7 0 0 0 12.5-3" /></>,
  monitor: <><path d="M3 19V5M3 19h18" /><path d="m6 15 4-4 3 2 6-7" /></>,
  tokens: <><circle cx="8" cy="15" r="4" /><path d="m11 12 9-9M16 7l2 2M18 5l2 2" /></>,
  variables: <><path d="M4 6h16M4 12h16M4 18h16" /><circle cx="9" cy="6" r="2" /><circle cx="15" cy="12" r="2" /><circle cx="7" cy="18" r="2" /></>,
  system: <><circle cx="12" cy="12" r="3" /><path d="m19.4 15 .1.1 1.2 1-1.5 2.6-1.5-.6a8 8 0 0 1-1.6.9l-.3 1.6h-3l-.3-1.6a8 8 0 0 1-1.6-.9l-1.5.6-1.5-2.6 1.2-1a8 8 0 0 1 0-1.8l-1.2-1 1.5-2.6 1.5.6a8 8 0 0 1 1.6-.9l.3-1.6h3l.3 1.6a8 8 0 0 1 1.6.9l1.5-.6 1.5 2.6-1.2 1a8 8 0 0 1 0 1.7Z" /></>,
  api: <><path d="M3 12h4l2-6 4 12 2-6h6" /><circle cx="12" cy="12" r="10" /></>,
  releases: <><path d="m20 13-7 7-10-10V3h7l10 10Z" /><circle cx="7.5" cy="7.5" r="1" /></>,
  netdisk: <><path d="M7 18h11a4 4 0 0 0 .4-8A6.5 6.5 0 0 0 6 8.5 4.8 4.8 0 0 0 7 18Z" /></>,
  home: <><path d="m3 10 9-7 9 7M5 9v12h14V9M9 21v-7h6v7" /></>
};

function NavIcon({ name }) {
  return <svg viewBox="0 0 24 24" fill="none" stroke="currentColor" strokeWidth="1.7" strokeLinecap="round" strokeLinejoin="round" aria-hidden="true">
    {NAV_ICONS[name]}
  </svg>;
}

function AdminSidebar() {
  const { hasPermission } = useAuth();
  const canManageRoles = hasPermission("roles.manage");
  const canManageUsers = hasPermission("users.manage");
  const canManageTickets = hasPermission("tickets.manage");
  const canManageOrders = hasPermission("orders.manage");
  const canManageLogs = hasPermission("logs.manage");
  const canMonitorSystem = hasPermission("system.monitor");
  const canManageSync = hasPermission("sync.manage");
  const canManageVariables = hasPermission("system.variables.manage");
  const canViewReleases = hasPermission("releases.view");
  const canManageNetdisk = hasPermission("netdisk.manage");
  const canManageProducts = hasPermission("products.manage");
  const canOpenAdmin = canManageRoles || canManageUsers || canManageTickets || canManageOrders || canManageLogs || canMonitorSystem || canManageSync || canManageVariables || canViewReleases || canManageNetdisk || canManageProducts;
  if (!canOpenAdmin) return null;

  const items = [
    ["/admin", "概览", "overview"],
    ...(canManageRoles ? [["/admin/roles", "角色与权限", "roles"]] : []),
    ...(canManageUsers ? [["/admin/users", "用户角色", "users"]] : []),
    ...(canManageTickets ? [["/admin/tickets", "客户工单", "tickets"]] : []),
    ...(canManageOrders ? [["/admin/orders", "订单管理", "orders"]] : []),
    ...(canManageProducts ? [["/admin/products", "商品管理", "products"]] : []),
    ...(canManageLogs ? [["/admin/logs", "API 日志", "logs"]] : []),
    ...(canManageLogs ? [["/admin/data-api-usage", "客户 API 统计", "logs"]] : []),
    ...(canManageLogs ? [["/admin/logins", "用户登录记录", "logins"]] : []),
    ...(canManageSync ? [["/admin/sync", "数据同步", "sync"]] : []),
    ...(canManageSync ? [["/admin/data-monitor", "数据监控", "monitor"]] : []),
    ...(canManageVariables ? [["/admin/tokens", "Token 管理", "tokens"]] : []),
    ...(canManageVariables ? [["/admin/variables", "系统变量", "variables"]] : []),
    ...(canMonitorSystem ? [["/admin/system", "系统监控", "system"]] : []),
    ...(canMonitorSystem ? [["/admin/api-tests", "API 一键测试", "api"]] : []),
    ...(canViewReleases ? [["/admin/releases", "Release 记录", "releases"]] : []),
    ...(canManageNetdisk ? [["/admin/netdisk", "百度网盘链接", "netdisk"]] : [])
  ];

  return (
    <aside className="admin-sidebar">
      <span className="sidebar-title">管理后台</span>
      <nav>
        {items.map(([to, label, icon]) => (
          <NavLink
            key={to}
            to={to}
            end={to === "/admin"}
            className={({ isActive }) => (isActive ? "sidebar-link active" : "sidebar-link")}
          >
            <NavIcon name={icon} />
            <span>{label}</span>
          </NavLink>
        ))}
      </nav>
      <Link className="sidebar-link admin-sidebar-home" to="/"><NavIcon name="home" /><span>返回首页</span></Link>
    </aside>
  );
}

export default function AdminLayout() {
  return (
    <Layout>
      <div className="admin-layout">
        <AdminSidebar />
        <main className="page-shell admin-content">
          <Outlet />
        </main>
      </div>
    </Layout>
  );
}
