import { useCallback, useState } from "react";
import { Link } from "react-router-dom";
import { apiRequest } from "../api.js";
import { useAuth } from "../app-context.jsx";
import { SectionLabel } from "../site-layout.jsx";
import { formatCount, formatTime } from "../lib/format.js";
import { AdminFeedback, AdminPagination, AdminPermissionNotice, AdminSearchForm, StatCards } from "../components/admin-ui.jsx";
import { useAdminList } from "../hooks/use-admin-list.js";

export default function AdminDataApiUsagePage() {
  const { isAuthenticated, hasPermission } = useAuth();
  const canManage = isAuthenticated && hasPermission("logs.manage");
  const [onlyLimited, setOnlyLimited] = useState(false);
  const [draftLimits, setDraftLimits] = useState({});
  const [savingEmail, setSavingEmail] = useState("");
  const [notice, setNotice] = useState("");
  // 该接口把客户分页数据包在 customers 里，用 select 统一成 items/total/page。
  const list = useAdminList({
    path: "/admin/data-api-usage",
    enabled: canManage,
    filters: { onlyLimited: onlyLimited ? "true" : "" },
    select: (response) => ({
      items: response?.customers?.items ?? [],
      total: response?.customers?.total ?? 0,
      page: response?.customers?.page
    })
  });
  const { data, page, pageSize, setPage, setPageSize, search, setSearch, submitSearch, totalPages, busy, error, setError, reload } = list;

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
      reload();
    } catch (requestError) {
      setError(requestError.message);
    } finally {
      setSavingEmail("");
    }
  }, [draftLimits, reload]);

  const overview = data?.overview;
  const customers = data?.customers;
  const apis = data?.apis ?? [];

  return <div className="admin-shell logs-admin-shell">
    <div className="admin-heading">
      <SectionLabel>QUANTFOLD ADMIN · CUSTOMER API USAGE</SectionLabel>
      <h1>客户 API 统计</h1>
      <p>统计 API 文档页「在线调用测试」（/api/data/{'{key}'}/records）的调用次数，可按客户设置每日上限，超限返回 429。</p>
      <p className="orders-admin-back"><Link to="/admin">← 返回管理后台</Link></p>
    </div>

    <AdminPermissionNotice signedIn={isAuthenticated} allowed={canManage} feature="客户 API 统计"
      deniedText="当前账户没有 API 日志管理权限。如需开通，请联系管理员。" />

    {canManage && <>
      <AdminFeedback error={error} notice={notice} />

      <StatCards items={[
        { label: "今日调用", value: formatCount(overview?.todayCalls) },
        { label: "累计调用", value: formatCount(overview?.totalCalls) },
        { label: "今日客户数", value: formatCount(overview?.todayCustomers) },
        { label: "今日超限拒绝", value: formatCount(overview?.rejectedToday) }
      ]} />

      <div className="logs-admin-toolbar">
        <AdminSearchForm value={search} onChange={setSearch} onSubmit={submitSearch}
          placeholder="搜索客户邮箱" busy={busy} />
        <div className="logs-admin-filters">
          <label className="logs-filter">范围
            <select value={onlyLimited ? "limited" : "all"} onChange={(event) => { setOnlyLimited(event.target.value === "limited"); setPage(1); }}>
              <option value="all">全部客户</option>
              <option value="limited">仅已设上限</option>
            </select>
          </label>
          <label className="admin-page-size">每页
            <select value={pageSize} onChange={(event) => setPageSize(Number(event.target.value))}>
              {[20, 50, 100].map((size) => <option key={size} value={size}>{size}</option>)}
            </select>
          </label>
          <button type="button" className="button button-outline" disabled={busy} onClick={reload}>刷新</button>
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
        <AdminPagination info={`第 ${customers.page} / ${totalPages} 页 · 共 ${formatCount(customers.total)} 个客户`}
          page={page} totalPages={totalPages} busy={busy} onPageChange={setPage} />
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
