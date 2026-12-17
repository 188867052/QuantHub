import { Link, NavLink, Outlet } from "react-router-dom";
import { useAuth } from "./app-context.jsx";
import { Layout } from "./site-layout.jsx";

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
    ["/admin", "概览"],
    ...(canManageRoles ? [["/admin/roles", "角色与权限"]] : []),
    ...(canManageUsers ? [["/admin/users", "用户角色"]] : []),
    ...(canManageTickets ? [["/admin/tickets", "客户工单"]] : []),
    ...(canManageOrders ? [["/admin/orders", "订单管理"]] : []),
    ...(canManageProducts ? [["/admin/products", "商品管理"]] : []),
    ...(canManageLogs ? [["/admin/logs", "API 日志"]] : []),
    ...(canManageLogs ? [["/admin/logins", "用户登录记录"]] : []),
    ...(canManageSync ? [["/admin/sync", "数据同步"]] : []),
    ...(canManageSync ? [["/admin/data-monitor", "数据监控"]] : []),
    ...(canManageVariables ? [["/admin/tokens", "Token 管理"]] : []),
    ...(canManageVariables ? [["/admin/variables", "系统变量"]] : []),
    ...(canMonitorSystem ? [["/admin/system", "系统监控"]] : []),
    ...(canMonitorSystem ? [["/admin/api-tests", "API 一键测试"]] : []),
    ...(canViewReleases ? [["/admin/releases", "Release 记录"]] : []),
    ...(canManageNetdisk ? [["/admin/netdisk", "百度网盘链接"]] : [])
  ];

  return (
    <aside className="admin-sidebar">
      <span className="sidebar-title">管理后台</span>
      <nav>
        {items.map(([to, label]) => (
          <NavLink
            key={to}
            to={to}
            end={to === "/admin"}
            className={({ isActive }) => (isActive ? "sidebar-link active" : "sidebar-link")}
          >
            {label}
          </NavLink>
        ))}
      </nav>
      <Link className="sidebar-link admin-sidebar-home" to="/">返回首页 ↗</Link>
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
