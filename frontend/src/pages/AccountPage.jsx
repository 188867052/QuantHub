import { useEffect } from "react";
import { Link, useNavigate } from "react-router-dom";
import { useAuth } from "../app-context.jsx";
import { SectionLabel } from "../site-layout.jsx";
import { openPasswordDialog } from "../components/password-dialog.jsx";

const ROLE_LABELS = { admin: "管理员", user: "普通用户" };

/** 会员中心「我的账户」：展示当前账号信息，提供修改密码入口。 */
export default function AccountPage() {
  const { accountEmail, isAuthenticated, roles, profileLoaded, signOut } = useAuth();
  const navigate = useNavigate();

  useEffect(() => {
    if (!isAuthenticated) navigate("/login?next=%2Faccount", { replace: true });
  }, [isAuthenticated, navigate]);

  if (!isAuthenticated) return null;

  const roleList = Array.isArray(roles) ? roles : [];
  const roleLabels = roleList.length ? roleList.map((role) => ROLE_LABELS[role] ?? role).join("、") : "普通用户";

  return <main className="member-page account-page">
    <SectionLabel>MEMBER CENTER · ACCOUNT</SectionLabel>
    <h1>我的账户</h1>
    <p className="account-page-lead">查看当前登录的账号信息，并管理账户安全设置。</p>

    <section className="account-info-card">
      <div className="account-info-icon">q</div>
      <div className="account-info-main">
        <span className="account-info-label">当前账户</span>
        <strong className="account-info-email">{accountEmail || "—"}</strong>
        <span className="account-info-status"><i />{isAuthenticated ? "已登录" : "未登录"}{!profileLoaded && <em>· 信息加载中…</em>}</span>
      </div>
    </section>

    <div className="account-detail-grid">
      <div className="account-detail-item">
        <span>登录邮箱</span>
        <strong>{accountEmail || "—"}</strong>
      </div>
      <div className="account-detail-item">
        <span>账户角色</span>
        <strong>{roleLabels}</strong>
      </div>
      <div className="account-detail-item">
        <span>账户类型</span>
        <strong>QuantFold 会员</strong>
      </div>
      <div className="account-detail-item">
        <span>数据访问</span>
        <strong>已开通</strong>
      </div>
    </div>

    <div className="account-actions">
      <button type="button" className="button button-lime" onClick={openPasswordDialog}>修改密码 <span aria-hidden="true">↗</span></button>
      <Link className="button button-outline" to="/orders">我的订单 <span aria-hidden="true">↗</span></Link>
      <button type="button" className="button button-outline account-signout" onClick={signOut}>退出登录</button>
    </div>

    <p className="account-page-note">修改密码后，当前会话会刷新，其他设备需重新登录。演示项目未集成邮箱验证与找回密码能力。</p>
  </main>;
}
