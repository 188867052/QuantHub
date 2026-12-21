import { useEffect, useState } from "react";
import { Link, NavLink, Outlet, useLocation } from "react-router-dom";
import { useAuth } from "./app-context";
import { usePurchase } from "./purchase-context";
import { Layout } from "./site-layout";
import { NAV_GROUPS, canOpenAdminConsole, filterNavGroups, isActivePath } from "./admin-nav-config";
import { AdminNavIcon } from "./components/admin-nav-icon";

function ChevronIcon() {
  return <svg className="nav-chevron" viewBox="0 0 24 24" fill="none" stroke="currentColor" strokeWidth="2" strokeLinecap="round" strokeLinejoin="round" aria-hidden="true">
    <path d="m9 18 6-6-6-6" />
  </svg>;
}

function AdminSidebar() {
  const { hasPermission } = useAuth();
  const { purchaseEnabled } = usePurchase();
  const pathname = useLocation().pathname;

  if (!canOpenAdminConsole(hasPermission)) return null;
  const groups = filterNavGroups(hasPermission, purchaseEnabled);

  // 默认展开全部分组；用户可手动收起任意分组，切换路由时当前分组自动展开。
  const [expanded, setExpanded] = useState(() => {
    const initial = {};
    NAV_GROUPS.forEach((group) => {
      if (group.items) initial[group.key] = true;
    });
    return initial;
  });

  useEffect(() => {
    setExpanded((prev) => {
      const next = { ...prev };
      NAV_GROUPS.forEach((group) => {
        if (group.items && group.items.some((item) => isActivePath(pathname, item.to))) {
          next[group.key] = true;
        }
      });
      return next;
    });
  }, [pathname]);

  return (
    <aside className="admin-sidebar">
      <span className="sidebar-title">管理后台</span>
      <nav>
        {groups.map((group) => {
          if (!group.items) {
            return (
              <NavLink
                key={group.key}
                to={group.to}
                end
                className={({ isActive }) => (isActive ? "sidebar-link admin-nav-single active" : "sidebar-link admin-nav-single")}
              >
                <AdminNavIcon name={group.icon} />
                <span>{group.label}</span>
              </NavLink>
            );
          }
          const active = group.items.some((item) => isActivePath(pathname, item.to));
          const open = expanded[group.key] ?? active;
          return (
            <div key={group.key} className={`admin-nav-group${active ? " is-active" : ""}${open ? " is-open" : ""}`}>
              <button
                type="button"
                className="admin-nav-group-toggle"
                aria-expanded={open}
                onClick={() => setExpanded((prev) => ({ ...prev, [group.key]: !open }))}
              >
                <AdminNavIcon name={group.icon} />
                <span>{group.label}</span>
                <ChevronIcon />
              </button>
              {open && (
                <div className="admin-nav-subitems">
                  {group.items.map((item) => (
                    <NavLink
                      key={item.to}
                      to={item.to}
                      className={({ isActive }) => (isActive ? "sidebar-link admin-nav-sub active" : "sidebar-link admin-nav-sub")}
                    >
                      <span>{item.label}</span>
                    </NavLink>
                  ))}
                </div>
              )}
            </div>
          );
        })}
      </nav>
      <Link className="sidebar-link admin-sidebar-home" to="/"><AdminNavIcon name="home" /><span>返回首页</span></Link>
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
