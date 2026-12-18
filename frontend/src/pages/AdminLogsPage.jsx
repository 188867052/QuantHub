import { useEffect, useState } from "react";
import { Link } from "react-router-dom";
import { apiRequest } from "../api.js";
import { useAuth } from "../app-context.jsx";
import { SectionLabel } from "../site-layout.jsx";
import { PAGE_SIZE_OPTIONS, formatTime } from "../lib/format.js";
import { AdminFeedback, AdminModal, AdminPagination, AdminPermissionNotice, AdminSearchForm, StatCards } from "../components/admin-ui.jsx";
import { useAdminList } from "../hooks/use-admin-list.js";

const METHOD_OPTIONS = [["", "全部方法"], ["GET", "GET"], ["POST", "POST"], ["PUT", "PUT"], ["DELETE", "DELETE"], ["PATCH", "PATCH"]];
const RESULT_OPTIONS = [["", "全部结果"], ["success", "成功"], ["failed", "失败"]];
const CLEAR_OPTIONS = [[30, "清理 30 天前"], [7, "清理 7 天前"], [90, "清理 90 天前"], [0, "清空全部"]];
const SORT_FIELDS = [["time", "请求时间"], ["duration", "耗时"], ["status", "状态码"], ["method", "方法"], ["path", "路径"], ["user", "用户"], ["ip", "来源 IP"]];
const SORT_DIRECTIONS = [["desc", "降序 ↓"], ["asc", "升序 ↑"]];
const DEFAULT_SORT_DIR = { time: "desc", duration: "desc", status: "desc", method: "asc", path: "asc", user: "asc", ip: "asc" };
const SORT_COLUMNS = [["time", "时间"], ["method", "方法"], ["path", "路径"], ["status", "状态"], ["duration", "耗时"], ["user", "用户"], ["ip", "来源 IP"]];

const formatDuration = (value) => `${Number(value ?? 0).toLocaleString("zh-CN", { maximumFractionDigits: 1 })} ms`;
const statusClass = (statusCode) => statusCode >= 500
  ? "log-status log-status-error"
  : statusCode >= 400 ? "log-status log-status-warn" : "log-status log-status-ok";

export default function AdminLogsPage() {
  const { isAuthenticated, hasPermission, signOut } = useAuth();
  const canManage = isAuthenticated && hasPermission("logs.manage");
  const [method, setMethod] = useState("");
  const [result, setResult] = useState("");
  const [from, setFrom] = useState("");
  const [to, setTo] = useState("");
  const [sortBy, setSortBy] = useState("time");
  const [sortDir, setSortDir] = useState("desc");
  const [clearDays, setClearDays] = useState(30);
  const [clearConfirmOpen, setClearConfirmOpen] = useState(false);
  const [clearError, setClearError] = useState("");
  const [detail, setDetail] = useState(null);
  const [clearing, setClearing] = useState(false);
  const [notice, setNotice] = useState("");
  const list = useAdminList({
    path: "/admin/logs",
    enabled: canManage,
    filters: { method, result, from, to, sortBy, sortDir },
    onUnauthorized: signOut
  });
  const { items, total, page, pageSize, totalPages, search, setSearch, submitSearch, setPage, setPageSize, busy, error, setError, reload } = list;

  useEffect(() => {
    if (!detail && !clearConfirmOpen) return undefined;
    const onKeyDown = (event) => {
      if (event.key !== "Escape") return;
      if (clearConfirmOpen) setClearConfirmOpen(false);
      else setDetail(null);
    };
    window.addEventListener("keydown", onKeyDown);
    return () => window.removeEventListener("keydown", onKeyDown);
  }, [detail, clearConfirmOpen]);

  const stats = list.data?.stats ?? { totalCalls: 0, failedCalls: 0, averageDurationMs: 0, callsToday: 0, topEndpoints: [] };
  const sortLabel = `${SORT_FIELDS.find(([value]) => value === sortBy)?.[1] ?? "请求时间"}${sortDir === "asc" ? "升序" : "降序"}`;

  const resetFilters = () => {
    setMethod(""); setResult(""); setSearch(""); submitSearch(""); setFrom(""); setTo("");
    setPage(1);
  };

  const changeSort = (field) => {
    if (field === sortBy) setSortDir((direction) => direction === "asc" ? "desc" : "asc");
    else { setSortBy(field); setSortDir(DEFAULT_SORT_DIR[field] ?? "asc"); }
    setPage(1);
  };

  const sortHeader = (field, label) => {
    const active = sortBy === field;
    return <th key={field} className="log-sort-head" aria-sort={active ? (sortDir === "asc" ? "ascending" : "descending") : "none"}>
      <button
        type="button"
        className={`log-sort${active ? " log-sort-active" : ""}`}
        onClick={() => changeSort(field)}
        title={`按${label}排序`}
      >
        {label}<span className="log-sort-arrow" aria-hidden="true">{active ? (sortDir === "asc" ? "↑" : "↓") : "↕"}</span>
      </button>
    </th>;
  };

  const openDetail = async (id) => {
    try {
      const log = await apiRequest(`/admin/logs/${id}`);
      setDetail(log);
    } catch (requestError) {
      setError(requestError.message);
    }
  };

  const clearLogs = async () => {
    setClearing(true);
    setNotice("");
    setClearError("");
    try {
      const response = await apiRequest(`/admin/logs/clear?olderThanDays=${clearDays}`, { method: "DELETE" });
      setNotice(`已清理 ${response.deleted} 条日志。`);
      setClearConfirmOpen(false);
      setDetail(null);
      setPage(1);
      reload();
    } catch (requestError) {
      setClearError(requestError.message);
    } finally {
      setClearing(false);
    }
  };

  return <div className="admin-shell logs-admin-shell">
    <div className="admin-heading">
      <SectionLabel>QUANTFOLD ADMIN · API LOGS</SectionLabel>
      <h1>API 日志管理</h1>
      <p>所有 /api 请求都会自动写入日志表，可按方法、结果、路径、用户与时间检索。</p>
      <p className="orders-admin-back"><Link to="/admin">← 返回管理后台</Link></p>
    </div>

    <AdminPermissionNotice signedIn={isAuthenticated} allowed={canManage} feature="API 日志管理" />

    {canManage && <>
      <AdminFeedback error={error} notice={notice} />

      <StatCards items={[
        { label: "调用总数", value: stats.totalCalls.toLocaleString("zh-CN") },
        { label: "失败请求", value: stats.failedCalls.toLocaleString("zh-CN") },
        { label: "平均耗时", value: formatDuration(stats.averageDurationMs) },
        { label: "今日调用", value: stats.callsToday.toLocaleString("zh-CN") }
      ]} />

      {stats.topEndpoints.length > 0 && <div className="logs-top-endpoints">
        <span className="logs-top-title">热门接口</span>
        {stats.topEndpoints.map((item) => <span className="logs-top-item" key={item.path}>
          <code>{item.path}</code><b>{item.count}</b>
        </span>)}
      </div>}

      <div className="logs-admin-toolbar">
        <AdminSearchForm value={search} onChange={setSearch} onSubmit={submitSearch}
          placeholder="搜索路径、邮箱或 IP…" inputLabel="搜索 API 日志" busy={busy} />
        <div className="logs-admin-filters">
          <label className="logs-filter">方法
            <select value={method} onChange={(event) => { setMethod(event.target.value); setPage(1); }}>
              {METHOD_OPTIONS.map(([value, label]) => <option value={value} key={value || "all-method"}>{label}</option>)}
            </select>
          </label>
          <label className="logs-filter">结果
            <select value={result} onChange={(event) => { setResult(event.target.value); setPage(1); }}>
              {RESULT_OPTIONS.map(([value, label]) => <option value={value} key={value || "all-result"}>{label}</option>)}
            </select>
          </label>
          <label className="logs-filter">起始
            <input type="date" value={from} onChange={(event) => { setFrom(event.target.value); setPage(1); }} />
          </label>
          <label className="logs-filter">截止
            <input type="date" value={to} onChange={(event) => { setTo(event.target.value); setPage(1); }} />
          </label>
          <label className="logs-filter">排序
            <select
              className="logs-sort-field"
              value={sortBy}
              onChange={(event) => { setSortBy(event.target.value); setSortDir(DEFAULT_SORT_DIR[event.target.value] ?? "asc"); setPage(1); }}
              aria-label="排序字段"
            >
              {SORT_FIELDS.map(([value, label]) => <option value={value} key={value}>{label}</option>)}
            </select>
          </label>
          <label className="logs-filter">顺序
            <select
              className="logs-sort-dir"
              value={sortDir}
              onChange={(event) => { setSortDir(event.target.value); setPage(1); }}
              aria-label="排序方向"
            >
              {SORT_DIRECTIONS.map(([value, label]) => <option value={value} key={value}>{label}</option>)}
            </select>
          </label>
          <button type="button" className="button button-outline" onClick={resetFilters}>重置</button>
          <button type="button" className="button button-outline" disabled={busy} onClick={reload}>刷新</button>
        </div>
      </div>

      <div className="logs-admin-actions">
        <label className="admin-page-size">每页
          <select value={pageSize} onChange={(event) => setPageSize(Number(event.target.value))}>
            {PAGE_SIZE_OPTIONS.map((size) => <option value={size} key={size}>{size}</option>)}
          </select>
        </label>
        <div className="logs-clear">
          <select value={clearDays} onChange={(event) => setClearDays(Number(event.target.value))} aria-label="清理范围">
            {CLEAR_OPTIONS.map(([days, label]) => <option value={days} key={days}>{label}</option>)}
          </select>
          <button type="button" className="button button-outline" disabled={clearing}
            onClick={() => { setDetail(null); setClearError(""); setClearConfirmOpen(true); }}>执行清理</button>
        </div>
      </div>

      {busy && <div className="admin-loading">正在加载日志…</div>}
      {!busy && items.length === 0 && !error && <div className="empty-state">没有符合条件的 API 日志。</div>}

      {items.length > 0 && <>
        <div className="table-scroll logs-admin-table">
          <table className="data-table">
            <thead>
              <tr>
                {SORT_COLUMNS.map(([field, label]) => sortHeader(field, label))}
                <th>操作</th>
              </tr>
            </thead>
            <tbody>
              {items.map((log) => <tr key={log.id}>
                <td className="order-time-cell">{formatTime(log.requestedAtUtc)}</td>
                <td><span className={`log-method log-method-${log.method.toLowerCase()}`}>{log.method}</span></td>
                <td className="logs-path-cell" title={log.path}>{log.path}</td>
                <td><span className={statusClass(log.statusCode)}>{log.statusCode}</span></td>
                <td className="order-time-cell">{formatDuration(log.durationMs)}</td>
                <td>{log.userEmail ?? "—"}</td>
                <td className="order-time-cell">{log.clientIp ?? "—"}</td>
                <td><button type="button" className="detail-link" onClick={() => openDetail(log.id)}>详情</button></td>
              </tr>)}
            </tbody>
          </table>
        </div>

        <div className="logs-admin-cards">
          {items.map((log) => <article className="log-card" key={log.id}>
            <div className="log-card-top">
              <span className={`log-method log-method-${log.method.toLowerCase()}`}>{log.method}</span>
              <span className={statusClass(log.statusCode)}>{log.statusCode}</span>
              <button type="button" className="detail-link" onClick={() => openDetail(log.id)}>详情</button>
            </div>
            <p className="logs-path-cell">{log.path}</p>
            <div className="log-card-foot">
              <span>{formatTime(log.requestedAtUtc)}</span>
              <span>{formatDuration(log.durationMs)}</span>
            </div>
            <p className="log-card-meta">{log.userEmail ?? "匿名"} · {log.clientIp ?? "未知 IP"}</p>
          </article>)}
        </div>

        <AdminPagination info={`第 ${page} / ${totalPages} 页 · 共 ${total} 条日志 · 按${sortLabel}`}
          page={page} totalPages={totalPages} busy={busy} onPageChange={setPage} />
      </>}
    </>}

    {clearConfirmOpen && <div className="modal-backdrop log-clear-backdrop" onClick={() => { if (!clearing) setClearConfirmOpen(false); }}>
      <section className="offer-modal log-clear-modal" role="dialog" aria-modal="true" aria-labelledby="log-clear-title"
        onClick={(event) => event.stopPropagation()}>
        <div className="log-clear-icon" aria-hidden="true">
          <svg viewBox="0 0 24 24" fill="none" stroke="currentColor" strokeWidth="1.7" strokeLinecap="round" strokeLinejoin="round">
            <path d="M4 7h16M10 11v6M14 11v6M5 7l1 14h12l1-14M9 7V4h6v3" />
          </svg>
        </div>
        <h2 id="log-clear-title">确认清理 API 日志？</h2>
        <p className="log-clear-description">清理后将无法恢复，请确认本次操作范围。</p>
        <div className="log-clear-summary">
          <span>清理范围</span>
          <strong>{clearDays === 0 ? "全部 API 日志" : `${clearDays} 天前的 API 日志`}</strong>
        </div>
        <p className="log-clear-warning">此操作不可撤销。</p>
        {clearError && <div className="inline-error log-clear-error">{clearError}</div>}
        <div className="log-clear-actions">
          <button type="button" className="button button-outline" onClick={() => setClearConfirmOpen(false)} disabled={clearing}>取消</button>
          <button type="button" className="button log-clear-confirm" onClick={clearLogs} disabled={clearing}>
            {clearing ? "清理中…" : "确认清理"}
          </button>
        </div>
      </section>
    </div>}

    {detail && <AdminModal className="log-detail-modal" title={`日志详情 #${detail.id}`} onClose={() => setDetail(null)}>
      <ul className="log-detail-list">
        {[
          ["请求时间", formatTime(detail.requestedAtUtc)],
          ["方法与路径", `${detail.method} ${detail.path}`],
          ["路由模板", detail.routeTemplate ?? "—"],
          ["查询串", detail.queryString || "—"],
          ["状态码", `${detail.statusCode} · ${detail.succeeded ? "成功" : "失败"}`],
          ["耗时", formatDuration(detail.durationMs)],
          ["用户", detail.userEmail ?? (detail.userId ? `用户 #${detail.userId}` : "匿名")],
          ["来源 IP", detail.clientIp ?? "—"],
          ["User-Agent", detail.userAgent ?? "—"],
          ["请求体", detail.requestBody || "—"],
          ["错误信息", detail.errorMessage || "—"]
        ].map(([label, value]) => <li key={label}><span>{label}</span><em>{value}</em></li>)}
      </ul>
    </AdminModal>}
  </div>;
}
