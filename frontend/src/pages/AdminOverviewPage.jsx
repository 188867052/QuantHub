import { Link } from "react-router-dom";
import { useAuth } from "../app-context.jsx";
import { SectionLabel } from "../site-layout.jsx";

export default function AdminOverviewPage() {
  const { isAuthenticated, hasPermission } = useAuth();
  const canManageRoles = isAuthenticated && hasPermission("roles.manage");
  const canManageUsers = isAuthenticated && hasPermission("users.manage");
  const canManageTickets = isAuthenticated && hasPermission("tickets.manage");
  const canManageOrders = isAuthenticated && hasPermission("orders.manage");
  const canManageLogs = isAuthenticated && hasPermission("logs.manage");
  const canMonitorSystem = isAuthenticated && hasPermission("system.monitor");
  const canViewReleases = isAuthenticated && hasPermission("releases.view");
  const canOpenAdmin = canManageRoles || canManageUsers || canManageTickets || canManageOrders || canManageLogs || canMonitorSystem || canViewReleases;

  const cards = [
    canManageRoles && ["/admin/roles", "角色与权限", "管理角色及其权限分配。"],
    canManageUsers && ["/admin/users", "用户角色", "为用户分配或移除角色。"],
    canManageTickets && ["/admin/tickets", "客户工单", "查看并处理客户工单。"],
    canManageOrders && ["/admin/orders", "订单管理", "查看全部客户订单。"],
    canManageLogs && ["/admin/logs", "API 日志", "查看、检索与清理 API 调用日志。"],
    canManageLogs && ["/admin/logins", "用户登录记录", "检索成功与失败的用户登录尝试。"],
    canMonitorSystem && ["/admin/system", "系统监控", "查看 CPU、内存、网络占用与 SQLite 文件大小。"],
    canViewReleases && ["/admin/releases", "Release 执行记录", "按批次查看每次发布执行的 SQL 脚本、耗时与结果。"]
  ].filter(Boolean);

  return (
    <div className="admin-shell">
      <div className="admin-heading">
        <SectionLabel>QUANTFOLD ADMIN</SectionLabel>
        <h1>管理后台</h1>
        <p>从左侧菜单选择要管理的模块。</p>
      </div>
      {!isAuthenticated && <div className="admin-message">请先<Link to="/account">登录</Link>后访问管理后台。</div>}
      {isAuthenticated && !canOpenAdmin && <div className="admin-message">当前账户没有管理权限。如需开通，请联系管理员。</div>}
      {canOpenAdmin && (
        <div className="admin-overview-grid">
          {cards.map(([to, title, desc]) => (
            <Link className="admin-overview-card" key={to} to={to}>
              <strong>{title}</strong>
              <span>{desc}</span>
              <em>进入 ↗</em>
            </Link>
          ))}
        </div>
      )}
    </div>
  );
}
