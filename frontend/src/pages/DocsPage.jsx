import { useEffect, useMemo, useState } from "react";
import { Link } from "react-router-dom";
import { apiRequest, apiUrl } from "../api.js";
import { Layout, SectionLabel } from "../site-layout.jsx";

const code = `curl "https://你的域名/api/datasets/cn-daily/records?symbol=600519.SH&limit=8"

# 不传日期时，默认返回库中最近一个已同步交易日的数据
# A股日线行情对应 Tushare daily：https://tushare.pro/document/2?doc_id=27`;

async function copyText(text) {
  try { await navigator.clipboard.writeText(text); return true; }
  catch {
    try {
      const area = document.createElement("textarea");
      area.value = text;
      area.style.position = "fixed";
      area.style.top = "-1000px";
      document.body.appendChild(area);
      area.select();
      const ok = document.execCommand("copy");
      document.body.removeChild(area);
      return ok;
    } catch { return false; }
  }
}

export default function DocsPage() {
  const [copied, setCopied] = useState(false);
  const [copiedKey, setCopiedKey] = useState("");

  const [apis, setApis] = useState([]);
  const [apiError, setApiError] = useState("");
  const [apiLoading, setApiLoading] = useState(true);
  const [search, setSearch] = useState("");
  const [selectedKey, setSelectedKey] = useState("");
  const [values, setValues] = useState({});
  const [limit, setLimit] = useState(20);
  const [call, setCall] = useState({ state: "idle", status: 0, elapsedMs: 0, url: "", body: null, error: "" });

  useEffect(() => {
    let active = true;
    apiRequest("/docs/apis")
      .then((list) => {
        if (!active) return;
        const items = Array.isArray(list) ? list : [];
        setApis(items);
        setApiError("");
        if (items.length > 0) setSelectedKey((current) => current || items[0].key);
      })
      .catch((e) => { if (active) setApiError(e.message); })
      .finally(() => { if (active) setApiLoading(false); });
    return () => { active = false; };
  }, []);

  const filtered = useMemo(() => {
    const term = search.trim().toLowerCase();
    if (!term) return apis;
    return apis.filter((api) =>
      `${api.key} ${api.displayName} ${api.apiName} ${api.table} ${api.description}`.toLowerCase().includes(term));
  }, [apis, search]);

  const selected = apis.find((api) => api.key === selectedKey) ?? null;

  const selectApi = (key) => {
    setSelectedKey(key);
    setValues({});
    setCall({ state: "idle", status: 0, elapsedMs: 0, url: "", body: null, error: "" });
  };

  const buildParams = () => {
    const params = new URLSearchParams();
    (selected?.inputs ?? []).forEach((field) => {
      const value = (values[field.name] ?? "").trim();
      if (value) params.set(field.name, value);
    });
    params.set("limit", String(Math.min(200, Math.max(1, Number(limit) || 20))));
    return params;
  };

  const requestPath = selected ? `/data/${selected.key}/records?${buildParams().toString()}` : "";
  const curlCommand = `curl "${window.location.origin}${apiUrl(requestPath)}"`;

  const runCall = async () => {
    if (!selected) return;
    setCall({ state: "loading", status: 0, elapsedMs: 0, url: apiUrl(requestPath), body: null, error: "" });
    const started = performance.now();
    try {
      const body = await apiRequest(requestPath);
      setCall({
        state: "done", status: 200,
        elapsedMs: Math.round(performance.now() - started),
        url: apiUrl(requestPath), body, error: ""
      });
    } catch (e) {
      setCall({
        state: "error", status: e.status ?? 0,
        elapsedMs: Math.round(performance.now() - started),
        url: apiUrl(requestPath), body: null, error: e.message
      });
    }
  };

  const copy = async (text, key) => {
    const ok = await copyText(text);
    if (!ok) return;
    setCopiedKey(key);
    setTimeout(() => setCopiedKey(""), 1800);
    if (key === "quickstart") { setCopied(true); setTimeout(() => setCopied(false), 1600); }
  };

  const responseJson = call.body ? JSON.stringify(call.body, null, 2) : "";
  const fields = call.body?.data?.fields ?? [];
  const rows = call.body?.data?.items ?? [];
  const showTable = call.state === "done" && rows.length > 0;

  return <Layout><main className="page-shell docs-layout">
    <aside className="docs-sidebar"><span className="sidebar-title">开发者文档</span><a className="sidebar-link active" href="#quickstart">快速开始</a><a className="sidebar-link" href="#auth">身份验证</a><a className="sidebar-link" href="#datasets">数据目录</a><a className="sidebar-link" href="#records">查询样本</a><a className="sidebar-link" href="#data-apis">基础数据 API</a><a className="sidebar-link" href="#console">在线调用测试</a><a className="sidebar-link" href="#errors">错误处理</a><div className="sidebar-help"><b>需要帮助？</b><span>查看研究指南，了解数据格式与工作流。</span><Link to="/learn">打开指南 ↗</Link></div></aside>
    <article className="docs-content">
      <div className="breadcrumbs"><Link to="/">首页</Link><span>/</span><span>API 文档</span></div>
      <SectionLabel>API 参考 · v1</SectionLabel><h1>几分钟内接入数据。</h1><p className="docs-lead">QuantFold API 使用标准 HTTP 和 JSON。示例数据无需 API Key 即可查看；用户账户用于后续访问控制。</p>
      <h2 id="quickstart">快速开始</h2><p>启动本地 API 后，你可以通过下面的请求读取可用数据集目录。</p>
      <div className="code-block"><div className="code-toolbar"><span>Terminal</span><button onClick={() => copy(code, "quickstart")}>{copied ? "已复制 ✓" : "复制命令"}</button></div><pre><code>{code}</code></pre></div>
      <h2 id="auth">身份验证</h2><p>注册或登录后，服务会返回短期访问令牌。受保护的资源通过 Authorization 请求头传递 Bearer Token。</p>
      <div className="code-block"><div className="code-toolbar"><span>HTTP Header</span></div><pre><code>Authorization: Bearer &lt;access_token&gt;</code></pre></div>
      <h2 id="datasets">数据目录</h2><p>列出数据集，可使用 <code>q</code> 关键字与 <code>market</code> 市场筛选。</p>
      <div className="endpoint"><span className="method get">GET</span><code>/api/datasets?q=日线&amp;market=A%20股</code></div>
      <h2 id="records">查询样本</h2><p>按数据集、证券代码和日期范围读取记录。A股日线行情（cn-daily）来自真实同步库，不传日期时默认返回库中最近一个已同步交易日的数据（自动跳过尚未同步的当天及非交易日）。格式支持 JSON 和 CSV，单次请求最多 5,000 条。</p>
      <div className="endpoint"><span className="method get">GET</span><code>/api/datasets/{'{slug}'}/records</code></div>
      <div className="parameter-table"><div><code>symbol</code><span>证券代码，例如 600519.SH</span></div><div><code>from / to</code><span>可选的起止日期，格式 yyyy-MM-dd</span></div><div><code>format</code><span>输出格式：json（默认）或 csv</span></div><div><code>limit</code><span>返回行数，范围 1–5000</span></div></div>

      <h2 id="data-apis">基础数据 API</h2>
      <p>与「数据监控」一致的 {apis.length || 14} 个基础数据接口，均由 Tushare 基础数据同步入库后提供查询。点击左侧接口查看参数与字段说明，并在下方直接调用测试；字段定义与 Tushare 官方文档保持一致。</p>
      {apiError && <div className="inline-error docs-api-feedback">接口目录加载失败：{apiError}</div>}
      {apiLoading && <div className="admin-loading">正在加载接口目录…</div>}
      {!apiLoading && !apiError && <div className="docs-api-explorer">
        <div className="docs-api-list">
          <label className="docs-api-search">
            <input type="search" value={search} onChange={(e) => setSearch(e.target.value)} placeholder="搜索接口 / 数据集 / 表名…" />
          </label>
          <div className="docs-api-count">{filtered.length} / {apis.length} 个接口</div>
          <div className="docs-api-items">
            {filtered.length === 0 && <div className="empty-state">没有匹配的接口。</div>}
            {filtered.map((api) => <button type="button" key={api.key}
              className={`docs-api-item${api.key === selectedKey ? " is-active" : ""}`}
              onClick={() => selectApi(api.key)}>
              <span className="docs-api-item-name">{api.displayName}</span>
              <code>{api.apiName}</code>
              <small>{api.table}</small>
            </button>)}
          </div>
        </div>

        <div className="docs-api-detail">
          {!selected && <div className="empty-state">请选择一个接口。</div>}
          {selected && <>
            <div className="docs-api-head">
              <div>
                <span className="method get">GET</span>
                <code className="docs-api-path">{selected.endpoint}</code>
              </div>
              <a className="detail-link" href={selected.docUrl} target="_blank" rel="noreferrer">Tushare 官方文档 →</a>
            </div>
            <p className="docs-api-description">{selected.description}</p>
            <div className="docs-api-meta">
              <span>落表：<b>{selected.table}</b></span>
              <span>主键：<b>{selected.primaryKey}</b></span>
              <span>doc_id：<b>{selected.docId}</b></span>
            </div>
            <div className="docs-api-meta">
              <span>权限/限量：<b>{selected.permission}</b></span>
              <span>同步策略：<b>{selected.strategy}</b></span>
            </div>

            <h3 className="docs-api-title">输入参数</h3>
            <div className="table-scroll"><table className="data-table docs-api-table">
              <thead><tr><th>名称</th><th>类型</th><th>必填</th><th>说明</th></tr></thead>
              <tbody>
                {selected.inputs.map((f) => <tr key={f.name}><td><code>{f.name}</code></td><td>{f.type}</td><td>{f.required}</td><td>{f.description}</td></tr>)}
                <tr><td><code>limit</code></td><td>int</td><td>N</td><td>返回行数，1–200，默认 20</td></tr>
              </tbody>
            </table></div>

            <h3 className="docs-api-title">输出字段 <small>（共 {selected.outputs.length} 个）</small></h3>
            <div className="table-scroll"><table className="data-table docs-api-table">
              <thead><tr><th>名称</th><th>类型</th><th>说明</th></tr></thead>
              <tbody>{selected.outputs.map((f) => <tr key={f.name}><td><code>{f.name}</code></td><td>{f.type}</td><td>{f.description}</td></tr>)}</tbody>
            </table></div>

            <div id="console" className="docs-console">
              <div className="docs-console-head">
                <h3>在线调用测试</h3>
                <span>无需 API Key，直接在页面发起真实请求</span>
              </div>
              <div className="docs-console-form">
                {selected.inputs.map((f) => <label className="docs-field" key={f.name}>
                  <span>{f.name} <em>{f.type} · {f.required === "Y" ? "必填" : "可选"}</em></span>
                  <input value={values[f.name] ?? ""} onChange={(e) => setValues((v) => ({ ...v, [f.name]: e.target.value }))}
                    placeholder={f.description} />
                </label>)}
                <label className="docs-field">
                  <span>limit <em>int · 1–200</em></span>
                  <input type="number" min="1" max="200" value={limit} onChange={(e) => setLimit(e.target.value)} />
                </label>
              </div>
              <div className="docs-console-actions">
                <button type="button" className="button button-lime" disabled={call.state === "loading"} onClick={runCall}>
                  {call.state === "loading" ? "请求中…" : "发送请求"}
                </button>
                <button type="button" className="button button-outline" onClick={() => copy(curlCommand, "curl")}>
                  {copiedKey === "curl" ? "已复制 ✓" : "复制 curl"}
                </button>
                {responseJson && <button type="button" className="button button-outline" onClick={() => copy(responseJson, "response")}>
                  {copiedKey === "response" ? "已复制 ✓" : "复制响应"}
                </button>}
              </div>
              <div className="docs-request-url"><span>请求地址</span><code>{curlCommand}</code></div>

              {call.state !== "idle" && <div className="docs-response">
                <div className="docs-response-head">
                  <strong>响应</strong>
                  <span className={call.state === "error" ? "docs-status docs-status-error" : "docs-status"}>
                    {call.state === "loading" ? "请求中" : call.state === "error" ? `HTTP ${call.status || "失败"}` : "200 OK"}
                  </span>
                  <span>{call.elapsedMs} ms</span>
                  {call.state === "done" && <span>{call.body?.data?.count ?? 0} 行 / 共 {call.body?.data?.total ?? 0} 行</span>}
                </div>
                {call.state === "error" && <div className="inline-error">{call.error}</div>}
                {showTable && <div className="table-scroll docs-response-table"><table className="data-table">
                  <thead><tr>{fields.map((f) => <th key={f}>{f}</th>)}</tr></thead>
                  <tbody>{rows.slice(0, 20).map((row, i) => <tr key={i}>{fields.map((f, j) => <td key={f}>{row[j] ?? "—"}</td>)}</tr>)}</tbody>
                </table></div>}
                {responseJson && <div className="code-block docs-response-json"><div className="code-toolbar"><span>JSON</span></div><pre><code>{responseJson.length > 20000 ? `${responseJson.slice(0, 20000)}\n… 已截断` : responseJson}</code></pre></div>}
                {call.state === "done" && rows.length === 0 && <div className="empty-state">该接口当前没有匹配的数据，可到「数据同步」执行对应任务后重试。</div>}
              </div>}
            </div>
          </>}
        </div>
      </div>}

      <h2 id="errors">错误处理</h2><p>错误响应包含可读的 <code>message</code> 字段。常见状态码：400 参数错误、401 身份验证失败、404 资源不存在。</p>
      <div className="docs-callout"><span>i</span><p>基础数据 API 为只读查询，单次最多返回 200 行；全部字段与参数说明与「数据监控」页的 Tushare 接口文档保持一致。</p></div>
    </article>
  </main></Layout>;
}
