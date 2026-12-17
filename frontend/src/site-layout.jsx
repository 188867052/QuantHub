import { useContext, useEffect, useRef, useState } from "react";
import { Link, NavLink } from "react-router-dom";
import { AuthContext, ThemeContext, useAuth } from "./app-context.jsx";
import { openPasswordDialog } from "./components/password-dialog.jsx";
import NotificationBell from "./notification-bell.jsx";

function Brand() {
  return <Link className="brand" to="/" aria-label="QuantFold 首页"><span className="brand-mark">q</span><span>quant<span className="brand-accent">fold</span></span></Link>;
}

function AccountMenu({ onClose }) {
  const { accountEmail, signOut, hasPermission } = useAuth();
  const canOpenAdmin = hasPermission("roles.manage") || hasPermission("users.manage") || hasPermission("tickets.manage");
  return <div className="account-menu" role="menu" aria-label="账户菜单">
    <div className="account-menu-head"><span>当前账户</span><strong>{accountEmail}</strong></div>
    <Link to="/account" onClick={onClose} role="menuitem">账户中心 <span aria-hidden="true">↗</span></Link>
    <Link to="/orders" onClick={onClose} role="menuitem">我的订单 <span aria-hidden="true">↗</span></Link>
    {canOpenAdmin && <Link to="/admin" onClick={onClose} role="menuitem">管理后台 <span aria-hidden="true">↗</span></Link>}
    {hasPermission("orders.manage") && <Link to="/admin/orders" onClick={onClose} role="menuitem">订单管理 <span aria-hidden="true">↗</span></Link>}
    <button type="button" role="menuitem" onClick={() => { onClose(); openPasswordDialog(); }}>修改密码 <span aria-hidden="true">↗</span></button>
    <button type="button" role="menuitem" className="account-menu-signout" onClick={() => { onClose(); signOut(); }}>退出登录</button>
  </div>;
}

function Header() {
  const [menuOpen, setMenuOpen] = useState(false);
  const [accountOpen, setAccountOpen] = useState(false);
  const accountRef = useRef(null);
  const { theme, toggleTheme } = useContext(ThemeContext);
  const { accountEmail, isAuthenticated } = useContext(AuthContext);
  const nav = [
    ["/", "首页"],
    ["/pricing", "购买"],
    ["/custom-data", "定制数据"],
    ["/catalog", "数据目录"],
    ["/docs", "API 文档"],
    ["/learn", "研究指南"],
    ["/support", "联系客服"]
  ];

  useEffect(() => {
    if (!accountOpen) return undefined;
    const onDown = (event) => {
      if (accountRef.current && !accountRef.current.contains(event.target)) setAccountOpen(false);
    };
    const onKey = (event) => { if (event.key === "Escape") setAccountOpen(false); };
    document.addEventListener("mousedown", onDown);
    document.addEventListener("keydown", onKey);
    return () => {
      document.removeEventListener("mousedown", onDown);
      document.removeEventListener("keydown", onKey);
    };
  }, [accountOpen]);

  return (
    <header className="site-header">
      <div className="nav-wrap">
        <Brand />
        <button className="menu-toggle" onClick={() => setMenuOpen(!menuOpen)} aria-label="切换导航">☰</button>
        <nav className={menuOpen ? "main-nav is-open" : "main-nav"}>
          {nav.map(([to, label]) => <NavLink key={to} to={to} end={to === "/"} onClick={() => setMenuOpen(false)}>{label}</NavLink>)}
          <NotificationBell />
          <button className="theme-toggle" onClick={toggleTheme} aria-label={`切换到${theme === "dark" ? "白天" : "黑夜"}模式`} title={`切换到${theme === "dark" ? "白天" : "黑夜"}模式`}>
            <span aria-hidden="true">{theme === "dark" ? "☀" : "☾"}</span>
            <span>{theme === "dark" ? "白天" : "黑夜"}</span>
          </button>
          <div className="account-menu-wrap" ref={accountRef}>
            {isAuthenticated
              ? <button className="nav-login account-menu-trigger" onClick={() => setAccountOpen((value) => !value)} aria-expanded={accountOpen} title={accountEmail} aria-label={`账户 ${accountEmail}`}>
                  {accountEmail} <span aria-hidden="true">{accountOpen ? "▲" : "▼"}</span>
                </button>
              : <Link className="nav-login" to="/account" aria-label="登录">登录 <span aria-hidden="true">↗</span></Link>}
            {isAuthenticated && accountOpen && <AccountMenu onClose={() => setAccountOpen(false)} />}
          </div>
        </nav>
      </div>
    </header>
  );
}

function Footer() {
  return (
    <footer className="site-footer">
      <div className="footer-main">
        <div><Brand /><p>让可靠的数据，成为每个好想法的起点。</p></div>
        <div className="footer-links">
          <Link to="/catalog">数据目录</Link><Link to="/docs">API 文档</Link>
          <Link to="/learn">研究指南</Link><Link to="/custom-data">定制数据</Link>
          <Link to="/support">联系客服</Link><Link to="/account">账户</Link>
        </div>
      </div>
      <div className="footer-bottom"><span>© 2026 QuantFold · 面向研究，不构成投资建议</span><span>数据样本为演示内容</span></div>
    </footer>
  );
}

export function Layout({ children }) {
  return <><Header />{children}<Footer /></>;
}

export function SectionLabel({ children }) {
  return <div className="section-label"><span />{children}</div>;
}

export function DatasetCard({ dataset }) {
  return (
    <Link className="dataset-card" to={`/catalog/${dataset.slug}`}>
      <div className="dataset-card-top">
        <span className="market-chip">{dataset.market}</span><span className="card-arrow">↗</span>
      </div>
      <h3>{dataset.name}</h3>
      <p>{dataset.description}</p>
      <div className="dataset-meta">
        <span><i className="meta-dot" />{dataset.frequency}</span>
        <span>{new Intl.NumberFormat("zh-CN").format(dataset.recordCount ?? 0)} 条</span>
      </div>
      <div className="coverage"><span>覆盖起点</span><strong>{dataset.coverageStart}</strong></div>
    </Link>
  );
}
