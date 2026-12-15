import { createContext, useContext, useEffect, useMemo, useState } from "react";
import { Link, NavLink, Route, Routes, useParams, useSearchParams } from "react-router-dom";
import { apiRequest, apiUrl } from "./api.js";

const ThemeContext = createContext({ theme: "dark", toggleTheme: () => {} });
const markets = ["全部市场", "A 股", "指数"];
const formatNumber = (value) => new Intl.NumberFormat("zh-CN").format(value ?? 0);
const fieldTypes = {
  tradeDate: "date", symbol: "string", time: "time", price: "decimal",
  volume: "int64", side: "string", open: "decimal", high: "decimal",
  low: "decimal", close: "decimal", amount: "decimal"
};
const fieldDescriptions = {
  tradeDate: "交易日期", symbol: "证券代码", time: "成交时间",
  price: "成交价格", volume: "成交量", side: "买卖方向",
  open: "开盘价", high: "最高价", low: "最低价", close: "收盘价",
  amount: "成交额"
};

function Brand() {
  return <Link className="brand" to="/" aria-label="QuantFold 首页"><span className="brand-mark">q</span><span>quant<span className="brand-accent">fold</span></span></Link>;
}

function Header() {
  const [menuOpen, setMenuOpen] = useState(false);
  const { theme, toggleTheme } = useContext(ThemeContext);
  const nav = [
    ["/catalog", "数据目录"],
    ["/docs", "API 文档"],
    ["/learn", "研究指南"],
    ["/pricing", "方案"]
  ];
  return (
    <header className="site-header">
      <div className="nav-wrap">
        <Brand />
        <button className="menu-toggle" onClick={() => setMenuOpen(!menuOpen)} aria-label="切换导航">☰</button>
        <nav className={menuOpen ? "main-nav is-open" : "main-nav"}>
          {nav.map(([to, label]) => <NavLink key={to} to={to} onClick={() => setMenuOpen(false)}>{label}</NavLink>)}
          <button className="theme-toggle" onClick={toggleTheme} aria-label={`切换到${theme === "dark" ? "白天" : "黑夜"}模式`} title={`切换到${theme === "dark" ? "白天" : "黑夜"}模式`}>
            <span aria-hidden="true">{theme === "dark" ? "☀" : "☾"}</span>
            <span>{theme === "dark" ? "白天" : "黑夜"}</span>
          </button>
          <Link className="nav-login" to="/account">登录 <span aria-hidden="true">↗</span></Link>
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
          <Link to="/learn">研究指南</Link><Link to="/account">账户</Link>
        </div>
      </div>
      <div className="footer-bottom"><span>© 2026 QuantFold · 面向研究，不构成投资建议</span><span>数据样本为演示内容</span></div>
    </footer>
  );
}

function Layout({ children }) {
  return <><Header />{children}<Footer /></>;
}

function SectionLabel({ children }) {
  return <div className="section-label"><span />{children}</div>;
}

function DatasetCard({ dataset }) {
  return (
    <Link className="dataset-card" to={`/catalog/${dataset.slug}`}>
      <div className="dataset-card-top">
        <span className="market-chip">{dataset.market}</span><span className="card-arrow">↗</span>
      </div>
      <h3>{dataset.name}</h3>
      <p>{dataset.description}</p>
      <div className="dataset-meta">
        <span><i className="meta-dot" />{dataset.frequency}</span>
        <span>{formatNumber(dataset.recordCount)} 条</span>
      </div>
      <div className="coverage"><span>覆盖起点</span><strong>{dataset.coverageStart}</strong></div>
    </Link>
  );
}

function HomePage() {
  const [datasets, setDatasets] = useState([]);
  const [error, setError] = useState("");

  useEffect(() => {
    apiRequest("/datasets?pageSize=3")
      .then((result) => setDatasets(result.items))
      .catch((err) => setError(err.message));
  }, []);

  return (
    <Layout>
      <main>
        <section className="hero">
          <div className="hero-grid">
            <div className="hero-copy">
              <div className="eyebrow"><span className="live-dot" />面向独立研究者与开发者</div>
              <h1>把市场数据<br /><span>变成研究优势。</span></h1>
              <p className="hero-description">整洁、可追溯、易于调用的量化数据。专注你的假设，不必把时间花在整理数据上。</p>
              <div className="hero-actions"><Link className="button button-lime" to="/catalog">探索数据目录 <span>↗</span></Link><Link className="button button-quiet" to="/docs">阅读 API 文档 <span>→</span></Link></div>
              <div className="hero-proof"><div className="avatar-stack"><b>Q</b><b>R</b><b>D</b></div><span>为严谨的研究工作流而构建</span></div>
            </div>
            <div className="hero-visual">
              <div className="terminal-card">
                <div className="terminal-head"><div className="window-dots"><i /><i /><i /></div><span>market_snapshot.py</span><span className="terminal-state">● DEMO PREVIEW</span></div>
                <div className="code-lines">
                  <div><span className="code-line-no">01</span><span className="code-muted">import</span> qfold <span className="code-muted">as</span> qf</div>
                  <div><span className="code-line-no">02</span></div>
                  <div><span className="code-line-no">03</span>client = qf.<span className="code-fn">connect</span>(<span className="code-string">"your_api_key"</span>)</div>
                  <div><span className="code-line-no">04</span></div>
                  <div><span className="code-line-no">05</span>bars = client.<span className="code-fn">daily</span>(</div>
                  <div><span className="code-line-no">06</span>  symbol=<span className="code-string">"600519.SH"</span>,</div>
                  <div><span className="code-line-no">07</span>  start=<span className="code-string">"2025-12-08"</span></div>
                  <div><span className="code-line-no">08</span>)</div>
                  <div className="terminal-result"><span className="code-line-no">09</span><span className="result-check">✓</span> 5 rows · 8 columns · 42 ms</div>
                </div>
                <div className="chart-area">
                  <div className="chart-top"><span>600519.SH · 日线</span><strong>1,452.00 <small>+1.24%</small></strong></div>
                  <svg viewBox="0 0 520 126" role="img" aria-label="示例行情趋势图">
                    <defs><linearGradient id="chartFill" x1="0" x2="0" y1="0" y2="1"><stop offset="0%" stopColor="#b6f36b" stopOpacity=".22" /><stop offset="100%" stopColor="#b6f36b" stopOpacity="0" /></linearGradient></defs>
                    <path d="M0 96 C24 90 23 75 47 79 S70 93 98 68 S127 72 146 55 S174 61 199 45 S225 54 246 47 S270 69 296 48 S320 53 342 37 S373 46 396 28 S426 41 450 20 S480 29 520 8 L520 126 L0 126Z" fill="url(#chartFill)" />
                    <path d="M0 96 C24 90 23 75 47 79 S70 93 98 68 S127 72 146 55 S174 61 199 45 S225 54 246 47 S270 69 296 48 S320 53 342 37 S373 46 396 28 S426 41 450 20 S480 29 520 8" fill="none" stroke="#b6f36b" strokeWidth="2.5" />
                    <line x1="0" y1="123" x2="520" y2="123" stroke="#343a33" />
                  </svg>
                  <div className="chart-axis"><span>09:30</span><span>10:30</span><span>13:30</span><span>15:00</span></div>
                </div>
              </div>
              <div className="floating-note"><span className="note-icon">↗</span><span><b>标准化字段</b><small>即取即用，专注研究</small></span></div>
            </div>
          </div>
          <div className="hero-index"><span>01 — 数据</span><span>研究的下一步，从这里开始</span><span>SCROLL TO EXPLORE ↓</span></div>
        </section>

        <section className="trust-strip"><span>覆盖研究流程的核心市场数据</span><div><b>A 股</b><i />指数<i />ETF<i />期货<i />港美股</div><span className="trust-note">持续维护 · 统一口径 · API 优先</span></section>

        <section className="section section-data">
          <div className="section-heading"><div><SectionLabel>从数据开始</SectionLabel><h2>为你的下一项研究<br />找到合适的数据。</h2></div><Link className="text-link" to="/catalog">浏览全部数据 <span>↗</span></Link></div>
          {error && <div className="inline-error">暂时无法连接 API：{error}。请启动后端服务后刷新。</div>}
          {datasets.length > 0 ? <div className="dataset-grid">{datasets.map((dataset) => <DatasetCard key={dataset.slug} dataset={dataset} />)}</div> : !error ? <div className="loading-row">正在加载数据目录…</div> : null}
        </section>

        <section className="section research-section">
          <div className="research-panel"><div className="research-text"><SectionLabel>为研究流程而建</SectionLabel><h2>少处理数据。<br /><span>多验证想法。</span></h2><p>从干净的样本开始，通过简单的 API 接口查询数据，再把结果放回你熟悉的研究环境。</p><Link className="button button-lime" to="/docs">查看接入方式 <span>↗</span></Link></div>
            <div className="workflow">
              <div className="workflow-step"><span>01</span><div><b>找到合适的数据</b><p>按市场、频率和字段快速浏览目录。</p></div><i>⌕</i></div>
              <div className="workflow-step"><span>02</span><div><b>验证字段与样本</b><p>先看演示接口结构，再接入你的流程。</p></div><i>◫</i></div>
              <div className="workflow-step"><span>03</span><div><b>开始构建策略</b><p>以 JSON 或 CSV 方式获取研究样本。</p></div><i>↗</i></div>
            </div>
          </div>
        </section>

        <section className="closing-cta"><div><SectionLabel>准备好开始了吗</SectionLabel><h2>让好问题，遇见好数据。</h2><p>浏览数据目录，找到可以验证你下一个想法的样本。</p></div><Link className="button button-lime" to="/catalog">开始探索 <span>↗</span></Link></section>
      </main>
    </Layout>
  );
}

function CatalogPage() {
  const [params, setParams] = useSearchParams();
  const [datasets, setDatasets] = useState([]);
  const [total, setTotal] = useState(0);
  const [error, setError] = useState("");
  const market = params.get("market") ?? "";
  const query = params.get("q") ?? "";

  useEffect(() => {
    const search = new URLSearchParams({ pageSize: "30" });
    if (market) search.set("market", market);
    if (query) search.set("q", query);
    apiRequest(`/datasets?${search}`)
      .then((result) => { setDatasets(result.items); setTotal(result.total); setError(""); })
      .catch((err) => setError(err.message));
  }, [market, query]);

  const setFilter = (key, value) => {
    const next = new URLSearchParams(params);
    if (value) next.set(key, value); else next.delete(key);
    setParams(next);
  };

  return <Layout><main className="page-shell">
    <div className="page-intro"><SectionLabel>数据目录 · {formatNumber(total)} 个数据集</SectionLabel><h1>找到你的研究数据。</h1><p>从经过整理的市场数据开始。浏览字段、覆盖区间和样本预览。</p></div>
    <div className="catalog-toolbar"><label className="search-field"><span>⌕</span><input value={query} onChange={(event) => setFilter("q", event.target.value)} placeholder="搜索名称、市场或字段…" /><kbd>⌘ K</kbd></label><div className="filter-group">{markets.map((item) => <button key={item} className={(market === (item === "全部市场" ? "" : item)) ? "filter-pill active" : "filter-pill"} onClick={() => setFilter("market", item === "全部市场" ? "" : item)}>{item}</button>)}</div></div>
    {error ? <div className="inline-error">{error}</div> : datasets.length ? <div className="dataset-grid">{datasets.map((dataset) => <DatasetCard key={dataset.slug} dataset={dataset} />)}</div> : <div className="empty-state">没有匹配的数据集，试试调整搜索条件。</div>}
  </main></Layout>;
}

function DatasetPage() {
  const { slug } = useParams();
  const [dataset, setDataset] = useState(null);
  const [rows, setRows] = useState([]);
  const [error, setError] = useState("");

  useEffect(() => {
    Promise.all([apiRequest(`/datasets/${slug}`), apiRequest(`/datasets/${slug}/records?limit=8`)])
      .then(([detail, records]) => { setDataset(detail); setRows(records); setError(""); })
      .catch((err) => setError(err.message));
  }, [slug]);

  if (error) return <Layout><main className="page-shell"><div className="inline-error">{error}</div><Link className="text-link" to="/catalog">← 返回目录</Link></main></Layout>;
  if (!dataset) return <Layout><main className="page-shell"><div className="loading-row">正在加载数据集…</div></main></Layout>;

  return <Layout><main className="page-shell">
    <div className="breadcrumbs"><Link to="/">首页</Link><span>/</span><Link to="/catalog">数据目录</Link><span>/</span><span>{dataset.name}</span></div>
    <div className="detail-heading"><div><span className="market-chip">{dataset.market} · {dataset.frequency}</span><h1>{dataset.name}</h1><p>{dataset.description}</p></div><a className="button button-lime" href={apiUrl(`/datasets/${slug}/records?format=csv&limit=100`)}>下载 CSV 样本 <span>↓</span></a></div>
    <div className="detail-stats"><div><span>覆盖起点</span><b>{dataset.coverageStart}</b></div><div><span>最近更新</span><b>{dataset.updatedOn}</b></div><div><span>记录规模</span><b>{formatNumber(dataset.recordCount)}</b></div><div><span>样本接口</span><b>JSON · CSV</b></div></div>
    <section className="detail-section"><div className="section-heading compact"><div><SectionLabel>字段字典</SectionLabel><h2>数据结构</h2></div><span className="field-count">{dataset.fields.length} 个字段</span></div>
      <div className="field-table-wrap"><table className="field-table"><thead><tr><th>字段</th><th>类型</th><th>说明</th></tr></thead><tbody>{dataset.fields.map((field) => <tr key={field}><td><code>{field}</code></td><td><span className="type-tag">{fieldTypes[field] ?? "string"}</span></td><td>{fieldDescriptions[field] ?? "数据字段"}</td></tr>)}</tbody></table></div>
    </section>
    <section className="detail-section"><div className="section-heading compact"><div><SectionLabel>样本预览</SectionLabel><h2>最近记录</h2></div><span className="sample-label">演示样本 · 非投资建议</span></div>
      {dataset.frequency === "Tick" ? <div className="empty-state">当前演示库仅提供逐笔数据字段字典，暂未准备逐笔记录。</div> : <div className="table-scroll"><table className="data-table"><thead><tr><th>交易日期</th><th>代码</th><th>开盘</th><th>最高</th><th>最低</th><th>收盘</th><th>成交量</th></tr></thead><tbody>{rows.length ? rows.map((row) => <tr key={`${row.symbol}-${row.tradeDate}`}><td>{row.tradeDate}</td><td className="symbol-cell">{row.symbol}</td><td>{Number(row.open).toFixed(2)}</td><td>{Number(row.high).toFixed(2)}</td><td>{Number(row.low).toFixed(2)}</td><td className="price-up">{Number(row.close).toFixed(2)}</td><td>{formatNumber(row.volume)}</td></tr>) : <tr><td className="empty-sample" colSpan="7">当前演示库暂未为这个数据集准备行情记录；字段定义可用于验证接入流程。</td></tr>}</tbody></table></div>}
    </section>
  </main></Layout>;
}

function DocsPage() {
  const [copied, setCopied] = useState(false);
  const code = `curl "http://localhost:5080/api/datasets/cn-daily/records?symbol=600519.SH&from=2025-12-08&format=json"`;
  const copy = async () => {
    try { await navigator.clipboard.writeText(code); setCopied(true); setTimeout(() => setCopied(false), 1600); }
    catch { setCopied(false); }
  };
  return <Layout><main className="page-shell docs-layout">
    <aside className="docs-sidebar"><span className="sidebar-title">开发者文档</span><a className="sidebar-link active" href="#quickstart">快速开始</a><a className="sidebar-link" href="#auth">身份验证</a><a className="sidebar-link" href="#datasets">数据目录</a><a className="sidebar-link" href="#records">查询样本</a><a className="sidebar-link" href="#errors">错误处理</a><div className="sidebar-help"><b>需要帮助？</b><span>查看研究指南，了解数据格式与工作流。</span><Link to="/learn">打开指南 ↗</Link></div></aside>
    <article className="docs-content">
      <div className="breadcrumbs"><Link to="/">首页</Link><span>/</span><span>API 文档</span></div>
      <SectionLabel>API 参考 · v1</SectionLabel><h1>几分钟内接入数据。</h1><p className="docs-lead">QuantFold API 使用标准 HTTP 和 JSON。示例数据无需 API Key 即可查看；用户账户用于后续访问控制。</p>
      <h2 id="quickstart">快速开始</h2><p>启动本地 API 后，你可以通过下面的请求读取可用数据集目录。</p>
      <div className="code-block"><div className="code-toolbar"><span>Terminal</span><button onClick={copy}>{copied ? "已复制 ✓" : "复制命令"}</button></div><pre><code>{code}</code></pre></div>
      <h2 id="auth">身份验证</h2><p>注册或登录后，服务会返回短期访问令牌。受保护的资源通过 Authorization 请求头传递 Bearer Token。</p>
      <div className="code-block"><div className="code-toolbar"><span>HTTP Header</span></div><pre><code>Authorization: Bearer &lt;access_token&gt;</code></pre></div>
      <h2 id="datasets">数据目录</h2><p>列出数据集，可使用 <code>q</code> 关键字与 <code>market</code> 市场筛选。</p>
      <div className="endpoint"><span className="method get">GET</span><code>/api/datasets?q=日线&amp;market=A%20股</code></div>
      <h2 id="records">查询样本</h2><p>按数据集、证券代码和日期范围读取演示记录。格式支持 JSON 和 CSV，单次请求最多 5,000 条。</p>
      <div className="endpoint"><span className="method get">GET</span><code>/api/datasets/{'{slug}'}/records</code></div>
      <div className="parameter-table"><div><code>symbol</code><span>证券代码，例如 600519.SH</span></div><div><code>from / to</code><span>可选的起止日期，格式 yyyy-MM-dd</span></div><div><code>format</code><span>输出格式：json（默认）或 csv</span></div><div><code>limit</code><span>返回行数，范围 1–5000</span></div></div>
      <h2 id="errors">错误处理</h2><p>错误响应包含可读的 <code>message</code> 字段。常见状态码：400 参数错误、401 身份验证失败、404 资源不存在。</p>
      <div className="docs-callout"><span>i</span><p>当前版本的数据目录与行情记录由 MSSQL 种子数据演示。接入真实行情源前，请替换演示数据并确认数据授权。</p></div>
    </article>
  </main></Layout>;
}

const guides = [
  ["研究起步", "如何建立可复现的量化研究环境？", "从目录结构、数据版本到实验记录，搭好一个稳定的研究工作流。", "6 分钟"],
  ["数据基础", "日线、分钟线与 Tick 如何选择？", "按策略周期与研究问题选择合适的行情粒度。", "8 分钟"],
  ["数据质量", "回测前需要检查哪些数据问题？", "缺失值、复权口径和幸存者偏差的基础检查清单。", "10 分钟"],
  ["开发实践", "用 Python 快速读取市场数据", "通过 HTTP 与 pandas 构建轻量级数据验证脚本。", "5 分钟"]
];

function LearnPage() {
  const [query, setQuery] = useState("");
  const filtered = useMemo(() => guides.filter((guide) => guide.join(" ").toLowerCase().includes(query.toLowerCase())), [query]);
  return <Layout><main className="page-shell">
    <div className="page-intro learn-intro"><SectionLabel>研究指南</SectionLabel><h1>把复杂问题，拆成清晰步骤。</h1><p>围绕数据、量化研究与开发流程的实用笔记。</p><label className="search-field learn-search"><span>⌕</span><input value={query} onChange={(event) => setQuery(event.target.value)} placeholder="搜索文章…" /></label></div>
    <div className="guide-grid">{filtered.map(([category, title, description, duration], index) => <article className="guide-card" key={title}><div className="guide-art"><span>0{index + 1}</span><div className={`guide-orbit orbit-${index}`}><i /></div></div><div className="guide-body"><span className="market-chip">{category}</span><h2>{title}</h2><p>{description}</p><div><span>{duration} 阅读</span><span>阅读文章 ↗</span></div></div></article>)}</div>
    {filtered.length === 0 && <div className="empty-state">没有找到相关文章。</div>}
  </main></Layout>;
}

const plans = [
  { label: "探索", price: "免费", description: "先了解数据结构与接入方式。", items: ["浏览数据目录", "演示样本 API", "基础字段字典"], action: "免费开始" },
  { label: "研究者", price: "联系咨询", description: "适合个人研究与团队工作流。", items: ["完整数据访问", "历史数据更新", "标准 API 支持"], featured: true, action: "申请访问" },
  { label: "团队", price: "定制", description: "为更复杂的数据需求与部署方式设计。", items: ["团队协作支持", "定制交付方案", "优先技术支持"], action: "联系团队" }
];

function PricingPage() {
  return <Layout><main className="page-shell">
    <div className="page-intro centered-intro"><SectionLabel>清晰的访问方案</SectionLabel><h1>先验证，再扩展。</h1><p>从公开样本开始，按你的研究需求选择访问方式。</p></div>
    <div className="pricing-grid">{plans.map((plan) => <article className={plan.featured ? "plan-card featured" : "plan-card"} key={plan.label}>{plan.featured && <div className="plan-ribbon">适合持续研究</div>}<span className="plan-label">{plan.label}</span><h2>{plan.price}</h2><p>{plan.description}</p><ul>{plan.items.map((item) => <li key={item}><span>✓</span>{item}</li>)}</ul><Link className={plan.featured ? "button button-lime" : "button button-outline"} to="/account">{plan.action} <span>↗</span></Link></article>)}</div>
    <p className="pricing-note">套餐页面为项目演示，不包含在线支付。请联系管理员配置真实访问权限与商业条款。</p>
  </main></Layout>;
}

function AccountPage() {
  const [mode, setMode] = useState("login");
  const [email, setEmail] = useState("");
  const [password, setPassword] = useState("");
  const [message, setMessage] = useState("");
  const [error, setError] = useState("");
  const [busy, setBusy] = useState(false);
  const [signedIn, setSignedIn] = useState(() => Boolean(localStorage.getItem("qf_token")));

  const submit = async (event) => {
    event.preventDefault();
    setBusy(true); setError(""); setMessage("");
    try {
      const result = await apiRequest(`/auth/${mode}`, { method: "POST", body: JSON.stringify({ email, password }) });
      localStorage.setItem("qf_token", result.accessToken);
      setSignedIn(true);
      setMessage(`已登录为 ${result.email}`);
    } catch (err) {
      setError(err.message);
    } finally {
      setBusy(false);
    }
  };

  const signOut = () => {
    localStorage.removeItem("qf_token");
    setSignedIn(false);
    setMessage("已退出登录。");
  };

  return <Layout><main className="account-shell">
    <div className="account-card">
      <div className="account-icon">q</div>
      {signedIn ? <><SectionLabel>账户已连接</SectionLabel><h1>欢迎回来。</h1><p>你的访问令牌保存在当前浏览器中。</p>{message && <div className="success-message">{message}</div>}<button className="button button-outline full-width" onClick={signOut}>退出登录</button></> :
      <><SectionLabel>QUANTFOLD ACCOUNT</SectionLabel><h1>{mode === "login" ? "继续你的研究。" : "创建研究账户。"}</h1><p>使用邮箱登录，管理你的数据访问。</p>
        <form className="account-form" onSubmit={submit}><label>邮箱地址<input type="email" autoComplete="email" required value={email} onChange={(event) => setEmail(event.target.value)} placeholder="name@example.com" /></label><label>密码<input type="password" autoComplete={mode === "login" ? "current-password" : "new-password"} required minLength={mode === "login" ? 1 : 10} maxLength="128" value={password} onChange={(event) => setPassword(event.target.value)} placeholder={mode === "login" ? "输入密码" : "至少 10 个字符"} /></label>{error && <div className="inline-error">{error}</div>}{message && <div className="success-message">{message}</div>}<button className="button button-lime full-width" disabled={busy}>{busy ? "处理中…" : mode === "login" ? "登录账户" : "创建账户"} <span>↗</span></button></form>
        <div className="account-switch">{mode === "login" ? "还没有账户？" : "已经有账户？"}<button onClick={() => { setMode(mode === "login" ? "register" : "login"); setError(""); }}>{mode === "login" ? "立即注册" : "返回登录"}</button></div>
        <p className="account-disclaimer">演示项目未集成邮箱验证、找回密码与支付能力。部署前请配置邮件服务和账户策略。</p>
      </>}
    </div>
  </main></Layout>;
}

function NotFoundPage() {
  return <Layout><main className="page-shell not-found"><SectionLabel>404 · 页面不存在</SectionLabel><h1>这条路径没有数据。</h1><Link className="button button-lime" to="/">返回首页</Link></main></Layout>;
}

export default function App() {
  const [theme, setTheme] = useState(() => document.documentElement.dataset.theme === "light" ? "light" : "dark");
  const toggleTheme = () => setTheme((current) => current === "dark" ? "light" : "dark");

  useEffect(() => {
    document.documentElement.dataset.theme = theme;
    document.querySelector('meta[name="theme-color"]')?.setAttribute("content", theme === "dark" ? "#111512" : "#f5f7f2");
    try {
      localStorage.setItem("qf-theme", theme);
    } catch {
      // The selected theme remains active for this page even if storage is unavailable.
    }
  }, [theme]);

  return <ThemeContext.Provider value={{ theme, toggleTheme }}>
    <Routes>
      <Route path="/" element={<HomePage />} />
      <Route path="/catalog" element={<CatalogPage />} />
      <Route path="/catalog/:slug" element={<DatasetPage />} />
      <Route path="/docs" element={<DocsPage />} />
      <Route path="/learn" element={<LearnPage />} />
      <Route path="/pricing" element={<PricingPage />} />
      <Route path="/account" element={<AccountPage />} />
      <Route path="*" element={<NotFoundPage />} />
    </Routes>
  </ThemeContext.Provider>;
}
