import { useContext, useState } from "react";
import { Link, NavLink } from "react-router-dom";
import { AuthContext, ThemeContext } from "./app-context.jsx";
import NotificationBell from "./notification-bell.jsx";

function Brand() {
  return <Link className="brand" to="/" aria-label="QuantFold 首页"><span className="brand-mark">q</span><span>quant<span className="brand-accent">fold</span></span></Link>;
}

function Header() {
  const [menuOpen, setMenuOpen] = useState(false);
  const { theme, toggleTheme } = useContext(ThemeContext);
  const { accountEmail, isAuthenticated } = useContext(AuthContext);
  const nav = [
    ["/pricing", "购买"],
    ["/custom-data", "定制数据"],
    ["/catalog", "数据目录"],
    ["/docs", "API 文档"],
    ["/learn", "研究指南"],
    ["/support", "联系客服"]
  ];
  return (
    <header className="site-header">
      <div className="nav-wrap">
        <Brand />
        <button className="menu-toggle" onClick={() => setMenuOpen(!menuOpen)} aria-label="切换导航">☰</button>
        <nav className={menuOpen ? "main-nav is-open" : "main-nav"}>
          {nav.map(([to, label]) => <NavLink key={to} to={to} onClick={() => setMenuOpen(false)}>{label}</NavLink>)}
          <NotificationBell />
          <button className="theme-toggle" onClick={toggleTheme} aria-label={`切换到${theme === "dark" ? "白天" : "黑夜"}模式`} title={`切换到${theme === "dark" ? "白天" : "黑夜"}模式`}>
            <span aria-hidden="true">{theme === "dark" ? "☀" : "☾"}</span>
            <span>{theme === "dark" ? "白天" : "黑夜"}</span>
          </button>
          <Link className="nav-login" to="/account" title={isAuthenticated ? accountEmail : undefined} aria-label={isAuthenticated ? `账户 ${accountEmail}` : "登录"}>
            {isAuthenticated ? accountEmail : "登录"} <span aria-hidden="true">↗</span>
          </Link>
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
