import { useCallback, useEffect, useState } from "react";
import { Link } from "react-router-dom";
import { apiRequest } from "../api.js";
import { useAuth } from "../app-context.jsx";
import { SectionLabel } from "../site-layout.jsx";

const formatTime = (value) => {
  if (!value) return "—";
  const date = new Date(value);
  return Number.isNaN(date.getTime()) ? "—" : date.toLocaleString("zh-CN", { hour12: false });
};

const formatCount = (value) => Number(value ?? 0).toLocaleString("zh-CN");

export default function AdminDataApiUsagePage() {
  const { isAuthenticated, hasPermission } = useAuth();
  const canManage = isAuthenticated && hasPermission("logs.manage");
  const [data, setData] = useState(null);
  const [page, setPage] = useState(1);
  const [pageSize, setPageSize] = useState(20);
  const [search, setSearch] = useState("");
  const [appliedSearch, setAppliedSearch] = useState("");
  const [onlyLimited, setOnlyLimited] = useState(false);
  const [draftLimits, setDraftLimits] = useState({});
  const [busy, setBusy] = useState(false);
  const [savingEmail, setSavingEmail] = useState("");
  const [error, setError] = useState("");
  const [notice, setNotice] = useState("");
  const [reloadKey, setReloadKey] = useState(0);

  useEffect(() => {
    if (!canManage) return undefined;
    let active = true;
    setBusy(true);
    const params = new URLSearchParams({ page: String(page), pageSize: String(pageSize) });
    if (appliedSearch) params.set("search", appliedSearch);
    if (onlyLimited) params.set("onlyLimited", "true");
    apiRequest(`/admin/data-api-usage?${params.toString()}`)
      .then((result) => {
        if (!active) return;
        setData(result);
        setError("");
      })
      .catch((requestError) => { if (active) setError(requestError.message); })
      .finally(() => { if (active) setBusy(false); });
    return () => { active = false; };
  }, [canManage, page, pageSize, appliedSearch, onlyLimited, reloadKey]);

  const submitSearch = (event) => {
    event.preventDefault();
    setPage(1);
    setAppliedSearch(search.trim());
  };

  const saveQuota = useCallback(async (email, currentLimit) => {
    const raw = draftLimits[email];
    const value = raw === undefined ? currentLimit : Number(raw);
    if (!Number.isInteger(value) || value < 0) {
      setError("每日上限须为不小于 0 的整数（0 表示不限）。");
      return;
    }
    setSavingEmail(email);
    setError("");
    setNotice("");
    try {
      const result = await apiRequest("/admin/data-api-usage/quotas", {
        method: "PUT",
        body: JSON.stringify({ email, dailyLimit: value })
      });
      setNotice(`已将 ${result.userEmail} 的每日上限设置为 ${result.dailyLimit === 0 ? "不限" : `${result.dailyLimit} 次`}。`);
      setDraftLimits((current) => {
        const next = { ...current };
        delete next[email];
        return next;
      });
      setReloadKey((key) => key + 1);
    } catch (requestError) {
      setError(requestError.message);
    } finally {
      setSavingEmail("");
    }
  }, [draftLimits]);

  const overview = data?.overview;
  const customers = data?.customers;
  const apis = data?.apis ?? [];
  const totalPages = Math.max(1, Math.ceil((customers?.total ?? 0) / (customers?.pageSize ?? pageSize)));

  return <div className="admin-shell logs-admin-shell">
    <div className="admin-heading">
      <SectionLabel>QUANTFOLD ADMIN · CUSTOMER API USAGE</SectionLabel>
      <h1>客户 API 统计</h1>
      <p>统计 API 文档页「在线调用测试」（/api/data/{'{key}'}/records）的调用次数，可按客户设置每日上限，超限返回 429。</p>
      <p className="orders-admin-back"><Link to="/admin">← 返回管理后台</Link></p>
    </div>

    {!isAuthenticated && <div className="admin-message">请先<Link to="/account">登录</Link>后访问客户 API 统计。</div>}
    {isAuthenticated && !canManage && <div className="admin-message">当前账户没有 API 日志管理权限。如需开通，请联系管理员。</div>}

    {canManage && <>
      {error && <div className="inline-error admin-feedback">{error}</div>}
      {notice && <div className="success-message admin-feedback">{notice}</div>}

      <div className="orders-admin-stats">
        <div className="stat-card"><span>今日调用</span><strong>{formatCount(overview?.todayCalls)}</strong></div>
        <div className="stat-card"><span>累计调用</span><strong>{formatCount(overview?.totalCalls)}</strong></div>
        <div className="stat-card"><span>今日客户数</span><strong>{formatCount(overview?.todayCustomers)}</strong></div>
        <div className="stat-card"><span>今日超限拒绝</span><strong>{formatCount(overview?.rejectedToday)}</strong></div>
      </div>

      <div className="logs-admin-toolbar">
        <form className="orders-admin-search" onSubmit={submitSearch}>
          <input value={search} placeholder="搜索客户邮箱" onChange={(event) => setSearch(event.target.value)} />
          <button type="submit" className="button button-outline" disabled={busy}>搜索</button>
        </form>
        <div className="logs-admin-filters">
          <label className="logs-filter">范围
            <select value={onlyLimited ? "limited" : "all"} onChange={(event) => { setOnlyLimited(event.target.value === "limited"); setPage(1); }}>
              <option value="all">全部客户</option>
              <option value="limited">仅已设上限</option>
            </select>
          </label>
          <label className="admin-page-size">每页
            <select value={pageSize} onChange={(event) => { setPageSize(Number(event.target.value)); setPage(1); }}>
              {[20, 50, 100].map((size) => <option key={size} value={size}>{size}</option>)}
            </select>
          </label>
          <button type="button" className="button button-outline" disabled={busy} onClick={() => setReloadKey((key) => key + 1)}>刷新</button>
        </div>
      </div>

      {busy && <div className="admin-loading">正在加载统计数据…</div>}
      {!busy && customers && customers.items.length === 0 && <div className="empty-state">暂无客户调用记录。</div>}

      {customers && customers.items.length > 0 && <>
        <div className="table-scroll">
          <table className="data-table">
            <thead>
              <tr><th>客户</th><th>今日调用</th><th>累计调用</th><th>今日超限</th><th>每日上限</th><th>最近调用</th></tr>
            </thead>
            <tbody>
              {customers.items.map((item) => <tr key={item.email}>
                <td>{item.signedIn ? <code>{item.email}</code> : <span className="admin-count">{item.email}</span>}</td>
                <td>{formatCount(item.todayCalls)}</td>
                <td>{formatCount(item.totalCalls)}</td>
                <td>{formatCount(item.rejectedToday)}</td>
                <td>
                  <div style={{ display: "flex", flexDirection: "column", gap: 6 }}>
                    <span>{item.dailyLimit > 0 ? `${formatCount(item.dailyLimit)} 次/日` : "不限"}</span>
                    {item.signedIn && <span style={{ display: "flex", gap: 6 }}>
                      <input type="number" min="0" step="1" style={{ width: 84 }}
                        aria-label={`${item.email} 每日上限`}
                        value={draftLimits[item.email] ?? String(item.dailyLimit)}
                        onChange={(event) => setDraftLimits((current) => ({ ...current, [item.email]: event.target.value }))} />
                      <button type="button" className="button button-outline"
                        disabled={savingEmail === item.email || (draftLimits[item.email] ?? String(item.dailyLimit)) === String(item.dailyLimit)}
                        onClick={() => saveQuota(item.email, item.dailyLimit)}>
                        {savingEmail === item.email ? "保存中…" : "保存"}
                      </button>
                    </span>}
                  </div>
                </td>
                <td className="order-time-cell">{formatTime(item.lastCalledAtUtc)}</td>
              </tr>)}
            </tbody>
          </table>
        </div>
        <div className="admin-pagination">
          <span className="admin-pagination-info">第 {customers.page} / {totalPages} 页 · 共 {formatCount(customers.total)} 个客户</span>
          <div className="admin-pagination-controls">
            <button type="button" className="button button-outline" onClick={() => setPage((value) => Math.max(1, value - 1))} disabled={page <= 1 || busy}>上一页</button>
            <button type="button" className="button button-outline" onClick={() => setPage((value) => Math.min(totalPages, value + 1))} disabled={page >= totalPages || busy}>下一页</button>
          </div>
        </div>
      </>}

      <section className="admin-panel">
        <div className="admin-panel-heading">
          <h2>按接口统计（今日）</h2>
          <span className="admin-count">{apis.length} 个接口</span>
        </div>
        {apis.length === 0 && <p className="admin-empty">暂无接口调用记录。</p>}
        {apis.length > 0 && <div className="table-scroll">
          <table className="data-table">
            <thead><tr><th>接口</th><th>今日调用</th><th>累计调用</th><th>今日超限</th><th>最近调用</th></tr></thead>
            <tbody>
              {apis.map((item) => <tr key={item.key}>
                <td><code>{item.key}</code></td>
                <td>{formatCount(item.todayCalls)}</td>
                <td>{formatCount(item.totalCalls)}</td>
                <td>{formatCount(item.rejectedToday)}</td>
                <td className="order-time-cell">{formatTime(item.lastCalledAtUtc)}</td>
              </tr>)}
            </tbody>
          </table>
        </div>}
      </section>
    </>}
  </div>;
}
