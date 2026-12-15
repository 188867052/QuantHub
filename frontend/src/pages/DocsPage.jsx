import { useState } from "react";
import { Link } from "react-router-dom";
import { Layout, SectionLabel } from "../site-layout.jsx";

export default function DocsPage() {
  const [copied, setCopied] = useState(false);
  const code = `curl "http://localhost:5081/api/datasets/cn-daily/records?symbol=600519.SH&from=2025-12-08&format=json"`;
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
