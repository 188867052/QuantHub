import { useEffect, useMemo, useState } from "react";
import { Link, useSearchParams } from "react-router-dom";
import { apiRequest, apiUrl } from "../api";
import { Layout, SectionLabel } from "../site-layout";
import { copyText } from "../lib/clipboard";
import { useCopiedKey } from "../hooks/use-flash-notice";
import { useExcelExport } from "../hooks/use-excel-export";
import { CollapseToggle } from "../components/admin-ui";

export default function DocsPage() {
  const [copiedKey, markCopied] = useCopiedKey(1800);
  const [params, setParams] = useSearchParams();
  const requestedKey = params.get("api") ?? "";

  const [apis, setApis] = useState([]);
  const [apiError, setApiError] = useState("");
  const [apiLoading, setApiLoading] = useState(true);
  const [search, setSearch] = useState("");
  const [selectedKey, setSelectedKey] = useState("");
  const [values, setValues] = useState({});
  const [limit, setLimit] = useState(20);
  const [call, setCall] = useState({ state: "idle", status: 0, elapsedMs: 0, url: "", body: null, error: "" });
  const { exporting, exportFile } = useExcelExport();
  const [collapsed, setCollapsed] = useState({ inputs: false, outputs: false, console: false });
  const toggleCollapse = (key) => setCollapsed((v) => ({ ...v, [key]: !v[key] }));

  useEffect(() => {
    let active = true;
    apiRequest("/docs/apis")
      .then((list) => {
        if (!active) return;
        const items = Array.isArray(list) ? list : [];
        setApis(items);
        setApiError("");
        if (items.length > 0) {
          const target = items.find((api) => api.key === requestedKey) ?? items[0];
          setSelectedKey(target.key);
        }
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

  // 目录页 /docs?api=<key> 深链：URL 参数变化时同步选中项。
  useEffect(() => {
    if (!requestedKey || apis.length === 0) return;
    const target = apis.find((api) => api.key === requestedKey);
    if (target && target.key !== selectedKey) {
      setSelectedKey(target.key);
      setValues({});
      setCall({ state: "idle", status: 0, elapsedMs: 0, url: "", body: null, error: "" });
    }
  }, [requestedKey, apis, selectedKey]);

  const selected = apis.find((api) => api.key === selectedKey) ?? null;

  const selectApi = (key) => {
    setSelectedKey(key);
    setValues({});
    setCall({ state: "idle", status: 0, elapsedMs: 0, url: "", body: null, error: "" });
    const next = new URLSearchParams(params);
    next.set("api", key);
    setParams(next, { replace: true });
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
    markCopied(key);
  };

  const startExport = () => {
    if (!selected) return;
    void exportFile(`/data/${encodeURIComponent(selected.key)}/export?${buildParams().toString()}`, {
      fallbackFileName: `${selected.key}.xlsx`,
      onError: (error) => setCall((c) => ({ ...c, state: "error", error: `导出失败：${error.message}` }))
    });
  };

  const responseJson = call.body ? JSON.stringify(call.body, null, 2) : "";
  const fields = call.body?.data?.fields ?? [];
  const rows = call.body?.data?.items ?? [];
  const showTable = call.state === "done" && rows.length > 0;

  return <Layout><main className="page-shell docs-layout">
    <aside className="docs-sidebar">
      {apiError && <div className="inline-error docs-api-feedback">接口目录加载失败：{apiError}</div>}
      {apiLoading && <div className="admin-loading">正在加载接口目录…</div>}
      {!apiLoading && !apiError && <div className="docs-api-list">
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
            <code>{api.apiName} <em className="docs-api-provider">{api.provider}</em></code>
            <small>{api.table}</small>
          </button>)}
        </div>
      </div>}
    </aside>
    <article className="docs-content">
      <div className="breadcrumbs"><Link to="/">首页</Link><span>/</span><span>API 文档</span></div>
      <SectionLabel>API 参考 · v1</SectionLabel><h1>基础数据 API。</h1><p className="docs-lead">参数与字段说明与各数据源官方文档保持一致，无需 API Key 即可在页面直接发起真实请求测试。</p>

      <div className="docs-api-detail">
          {!selected && <div className="empty-state">请选择一个接口。</div>}
          {selected && <>
            <div className="docs-api-head">
              <div>
                <span className="method get">GET</span>
                <code className="docs-api-path">{selected.endpoint}</code>
              </div>
              <a className="detail-link" href={selected.docUrl} target="_blank" rel="noreferrer">{selected.provider} 官方文档 →</a>
            </div>
            <p className="docs-api-description">{selected.description}</p>
            <div className="docs-api-meta">
              <span>落表：<b>{selected.table}</b></span>
              <span>主键：<b>{selected.primaryKey}</b></span>
              <span>{selected.provider} 标识：<b>{selected.docRef}</b></span>
            </div>
            <div className="docs-api-meta">
              <span>权限/限量：<b>{selected.permission}</b></span>
              <span>同步策略：<b>{selected.strategy}</b></span>
            </div>

            <div className="docs-section-head">
              <h3 className="docs-api-title">输入参数</h3>
              <CollapseToggle collapsed={collapsed.inputs} onToggle={() => toggleCollapse("inputs")} label="输入参数" />
            </div>
            {!collapsed.inputs && <div className="table-scroll"><table className="data-table docs-api-table">
              <thead><tr><th>名称</th><th>类型</th><th>必填</th><th>说明</th></tr></thead>
              <tbody>
                {selected.inputs.map((f) => <tr key={f.name}><td><code>{f.name}</code></td><td>{f.type}</td><td>{f.required}</td><td>{f.description}</td></tr>)}
                <tr><td><code>limit</code></td><td>int</td><td>N</td><td>返回行数，1–200，默认 20</td></tr>
              </tbody>
            </table></div>}

            <div className="docs-section-head">
              <h3 className="docs-api-title">输出字段 <small>（共 {selected.outputs.length} 个）</small></h3>
              <CollapseToggle collapsed={collapsed.outputs} onToggle={() => toggleCollapse("outputs")} label="输出字段" />
            </div>
            {!collapsed.outputs && <div className="table-scroll"><table className="data-table docs-api-table">
              <thead><tr><th>名称</th><th>类型</th><th>说明</th></tr></thead>
              <tbody>{selected.outputs.map((f) => <tr key={f.name}><td><code>{f.name}</code></td><td>{f.type}</td><td>{f.description}</td></tr>)}</tbody>
            </table></div>}

            <div id="console" className="docs-console">
              <div className="docs-console-head">
                <h3>在线调用测试</h3>
                <span>无需 API Key，直接在页面发起真实请求</span>
                <CollapseToggle collapsed={collapsed.console} onToggle={() => toggleCollapse("console")} label="在线调用测试" />
              </div>
              {!collapsed.console && <>
              <div className="docs-console-form">
                {selected.inputs.map((f) => <label className="docs-field" key={f.name}>
                  <span>{f.name} <em>{f.type} · {f.required === "Y" ? "必填" : "可选"}</em></span>
                  <input value={values[f.name] ?? ""} onChange={(e) => setValues((v) => ({ ...v, [f.name]: e.target.value }))}
                    placeholder={f.description} />
                </label>)}
                <label className="docs-field">
                  <span>limit <em>int · 1–200</em></span>
                  <input type="number" min={1} max={200} value={limit} onChange={(e) => setLimit(Number(e.target.value))} />
                </label>
              </div>
              <div className="docs-console-actions">
                <button type="button" className="button button-lime" disabled={call.state === "loading"} onClick={runCall}>
                  {call.state === "loading" ? "请求中…" : "发送请求"}
                </button>
                <button type="button" className="button button-outline" disabled={exporting} onClick={startExport}>
                  {exporting ? "导出中…" : "导出 Excel"}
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
              </>}
            </div>
          </>}
      </div>
    </article>
  </main></Layout>;
}
