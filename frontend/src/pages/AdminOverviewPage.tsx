import { Link } from "react-router-dom";
import { useAuth } from "../app-context";
import { usePurchase } from "../purchase-context";
import { AdminPermissionNotice, AdminHeading } from "../components/admin-ui";
import { AdminNavIcon } from "../components/admin-nav-icon";
import { canOpenAdminConsole, filterNavGroups } from "../admin-nav-config";

export default function AdminOverviewPage() {
  const { isAuthenticated, hasPermission } = useAuth();
  const { purchaseEnabled } = usePurchase();
  const canOpenAdmin = canOpenAdminConsole(hasPermission);
  const groups = filterNavGroups(hasPermission, purchaseEnabled).filter((group) => group.items?.length);

  return (
    <div className="admin-shell">
      <AdminHeading eyebrow="QUANTHUB ADMIN" title={<>管理后台</>} description={<>按模块选择要管理的功能。</>} backTo={null} />
      <AdminPermissionNotice signedIn={isAuthenticated} allowed={canOpenAdmin} feature="管理后台" deniedText="当前账户没有管理权限。如需开通，请联系管理员。" />
      {canOpenAdmin && (
        <div className="admin-overview-sections">
          {groups.map((group) => (
            <section className="admin-overview-section" key={group.key}>
              <h2 className="admin-overview-section-title"><AdminNavIcon name={group.icon} />{group.label}</h2>
              <div className="admin-overview-grid">
                {group.items.map((item) => (
                  <Link className="admin-overview-card" key={item.to} to={item.to}>
                    <AdminNavIcon name={item.icon} className="admin-overview-card-icon" />
                    <strong>{item.label}</strong>
                    <span>{item.desc}</span>
                    <em>进入 ↗</em>
                  </Link>
                ))}
              </div>
            </section>
          ))}
        </div>
      )}
    </div>
  );
}
