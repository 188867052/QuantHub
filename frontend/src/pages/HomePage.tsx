import { useEffect, useState } from "react";
import { Link } from "react-router-dom";
import { apiRequest } from "../api";
import { DatasetCard, Layout, SectionLabel } from "../site-layout";

export default function HomePage() {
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
              <Link className="trial-banner" to="/trial"><span className="trial-banner-tag">限时</span> 免费申请 API 试用，审批通过即送 30 天全接口访问 <span aria-hidden="true">→</span></Link>
              <div className="eyebrow"><span className="live-dot" />面向独立研究者与开发者</div>
              <h1>把市场数据<br /><span>变成研究优势。</span></h1>
              <p className="hero-description">整洁、可追溯、易于调用的量化数据。专注你的假设，不必把时间花在整理数据上。</p>
              <div className="hero-actions"><Link className="button button-lime" to="/trial">申请试用 <span>↗</span></Link><Link className="button button-quiet" to="/catalog">探索数据目录 <span>↗</span></Link><Link className="button button-quiet" to="/docs">阅读 API 文档 <span>→</span></Link></div>
              <div className="hero-proof"><div className="avatar-stack"><b>Q</b><b>R</b><b>D</b></div><span>为严谨的研究工作流而构建</span></div>
            </div>
            <div className="hero-visual">
              <div className="terminal-card">
                <div className="terminal-head"><div className="window-dots"><i /><i /><i /></div><span>market_snapshot.py</span><span className="terminal-state">● DEMO PREVIEW</span></div>
                <div className="code-lines">
                  <div><span className="code-line-no">01</span><span className="code-muted">import</span> quanthub <span className="code-muted">as</span> qh</div>
                  <div><span className="code-line-no">02</span></div>
                  <div><span className="code-line-no">03</span>client = qh.<span className="code-fn">connect</span>(<span className="code-string">"your_api_key"</span>)</div>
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
