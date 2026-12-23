import { useContext, useEffect, useRef, useState } from "react";
import { Link, NavLink } from "react-router-dom";
import { AuthContext, ThemeContext, useAuth } from "./app-context";
import { usePurchase } from "./purchase-context";
import { openPasswordDialog } from "./components/password-dialog";
import { SsoLoginLink } from "./components/sso-login-link";
import NotificationBell from "./notification-bell";
import { SSO_SITES } from "./lib/sites";

function BrandMark() {
  return <><span className="brand-mark">q</span><span>quant<span className="brand-accent">fold</span></span></>;
}

/** 左上角品牌名：点击展开 SSO 站点下拉，可切换到其他已接入单点登录的站点。 */
export function Brand() {
  const [open, setOpen] = useState(false);
  const ref = useRef(null);

  useEffect(() => {
    if (!open) return undefined;
    const onDown = (event) => { if (ref.current && !ref.current.contains(event.target)) setOpen(false); };
    const onKey = (event) => { if (event.key === "Escape") setOpen(false); };
    document.addEventListener("mousedown", onDown);
    document.addEventListener("keydown", onKey);
    return () => {
      document.removeEventListener("mousedown", onDown);
      document.removeEventListener("keydown", onKey);
    };
  }, [open]);

  return <div className="brand-switcher" ref={ref}>
    <button type="button" className="brand brand-trigger" onClick={() => setOpen((value) => !value)}
      aria-label="切换站点" aria-expanded={open} title="切换站点">
      <BrandMark /><span className="brand-caret" aria-hidden="true">{open ? "▲" : "▼"}</span>
    </button>
    {open && <div className="site-menu" role="menu" aria-label="切换站点">
      <div className="site-menu-head">切换站点</div>
      {SSO_SITES.map((site) => site.url === "/"
        ? <Link key={site.id} to="/" role="menuitem" className="site-menu-item is-current" onClick={() => setOpen(false)}>
            <span className="site-menu-item-label"><strong>{site.name}</strong><small>{site.description}</small></span>
            <span className="site-menu-current">当前</span>
          </Link>
        : <a key={site.id} href={site.url} role="menuitem" className="site-menu-item" target="_blank" rel="noreferrer" onClick={() => setOpen(false)}>
            <span className="site-menu-item-label"><strong>{site.name}</strong><small>{site.description}</small></span>
            <span className="site-menu-arrow" aria-hidden="true">↗</span>
          </a>)}
      <div className="site-menu-foot">站点均已接入 SSO，登录一次即可访问</div>
    </div>}
  </div>;
}

const ACCOUNT_MENU_ICONS = {
  user: <><circle cx="12" cy="8" r="3.5" /><path d="M4.5 20a7.5 7.5 0 0 1 15 0" /></>,
  orders: <><path d="M6 3h9l4 4v14H5V3h1Z" /><path d="M14 3v5h5M8 12h8M8 16h8" /></>,
  admin: <><rect x="3.5" y="3.5" width="7" height="7" rx="1" /><rect x="13.5" y="3.5" width="7" height="7" rx="1" /><rect x="3.5" y="13.5" width="7" height="7" rx="1" /><rect x="13.5" y="13.5" width="7" height="7" rx="1" /></>,
  password: <><rect x="4" y="10" width="16" height="11" rx="2" /><path d="M8 10V7a4 4 0 0 1 8 0v3M12 14v3" /></>,
  signout: <><path d="M10 17l5-5-5-5M15 12H3" /><path d="M12 4h7v16h-7" /></>
};

function AccountMenuIcon({ name }) {
  return <svg viewBox="0 0 24 24" fill="none" stroke="currentColor" strokeWidth="1.7" strokeLinecap="round" strokeLinejoin="round" aria-hidden="true">
    {ACCOUNT_MENU_ICONS[name]}
  </svg>;
}

function AccountMenu({ onClose }) {
  const { accountEmail, signOut, hasPermission } = useAuth();
  const { purchaseEnabled } = usePurchase();
  const canOpenAdmin = hasPermission("roles.manage") || hasPermission("users.manage") || hasPermission("tickets.manage");
  return <div className="account-menu" role="menu" aria-label="账户菜单">
    <div className="account-menu-head">
      <span className="account-menu-head-title"><AccountMenuIcon name="user" />当前账户</span>
      <strong>{accountEmail}</strong>
    </div>
    <Link to="/account" onClick={onClose} role="menuitem">
      <span className="account-menu-item-label"><AccountMenuIcon name="user" />会员中心</span><span className="account-menu-arrow" aria-hidden="true">↗</span>
    </Link>
    {purchaseEnabled && <Link to="/orders" onClick={onClose} role="menuitem">
      <span className="account-menu-item-label"><AccountMenuIcon name="orders" />我的订单</span><span className="account-menu-arrow" aria-hidden="true">↗</span>
    </Link>}
    {canOpenAdmin && <Link to="/admin" onClick={onClose} role="menuitem">
      <span className="account-menu-item-label"><AccountMenuIcon name="admin" />管理后台</span><span className="account-menu-arrow" aria-hidden="true">↗</span>
    </Link>}
    {purchaseEnabled && hasPermission("orders.manage") && <Link to="/admin/orders" onClick={onClose} role="menuitem">
      <span className="account-menu-item-label"><AccountMenuIcon name="orders" />订单管理</span><span className="account-menu-arrow" aria-hidden="true">↗</span>
    </Link>}
    <button type="button" role="menuitem" onClick={() => { onClose(); openPasswordDialog(); }}>
      <span className="account-menu-item-label"><AccountMenuIcon name="password" />修改密码</span>
    </button>
    <button type="button" role="menuitem" className="account-menu-signout" onClick={() => { onClose(); signOut(); }}>
      <span className="account-menu-item-label"><AccountMenuIcon name="signout" />退出登录</span>
    </button>
  </div>;
}

function Header() {
  const [menuOpen, setMenuOpen] = useState(false);
  const [accountOpen, setAccountOpen] = useState(false);
  const accountRef = useRef(null);
  const { theme, toggleTheme } = useContext(ThemeContext);
  const { accountEmail, isAuthenticated } = useContext(AuthContext);
  const { purchaseEnabled } = usePurchase();
  const nav = [
    ["/", "首页"],
    ...(purchaseEnabled ? [["/pricing", "购买"]] : []),
    ["/catalog", "数据目录"],
    ["/docs", "API 文档"],
    ["/learn", "研究指南"],
    ["/trial", "申请试用"],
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
                  <AccountMenuIcon name="user" />{accountEmail} <span aria-hidden="true">{accountOpen ? "▲" : "▼"}</span>
                </button>
              : <SsoLoginLink className="nav-login" ariaLabel="登录">登录 <span aria-hidden="true">↗</span></SsoLoginLink>}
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
          <Link to="/support">联系客服</Link><Link to="/account">会员中心</Link>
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
