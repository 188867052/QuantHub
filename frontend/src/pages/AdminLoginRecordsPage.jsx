import { useEffect, useState } from "react";
import { Link } from "react-router-dom";
import { apiRequest } from "../api.js";
import { useAuth } from "../app-context.jsx";
import { SectionLabel } from "../site-layout.jsx";

const PAGE_SIZE_OPTIONS = [20, 50, 100];
const formatTime = (value) => new Date(value).toLocaleString("zh-CN", { hour12: false });

export default function AdminLoginRecordsPage() {
  const { isAuthenticated, hasPermission } = useAuth();
  const canManage = isAuthenticated && hasPermission("logs.manage");
  const [records, setRecords] = useState([]);
  const [total, setTotal] = useState(0);
  const [todayLoginUsers, setTodayLoginUsers] = useState(0);
  const [page, setPage] = useState(1);
  const [pageSize, setPageSize] = useState(20);
  const [search, setSearch] = useState("");
  const [appliedSearch, setAppliedSearch] = useState("");
  const [result, setResult] = useState("");
  const [from, setFrom] = useState("");
  const [to, setTo] = useState("");
  const [busy, setBusy] = useState(false);
  const [error, setError] = useState("");

  useEffect(() => {
    if (!canManage) return undefined;
    let active = true;
    const params = new URLSearchParams();
    params.set("page", String(page));
    params.set("pageSize", String(pageSize));
    if (appliedSearch) params.set("search", appliedSearch);
    if (result) params.set("result", result);
    if (from) params.set("from", from);
    if (to) params.set("to", to);

    setBusy(true);
    apiRequest(`/admin/login-records?${params.toString()}`)
      .then((response) => {
        if (!active) return;
        setRecords(response.items);
        setTotal(response.total);
        setTodayLoginUsers(response.todayLoginUsers ?? 0);
        setError("");
      })
      .catch((requestError) => {
        if (active) setError(requestError.message);
      })
      .finally(() => {
        if (active) setBusy(false);
      });

    return () => { active = false; };
  }, [canManage, page, pageSize, appliedSearch, result, from, to]);

  const submitSearch = (event) => {
    event.preventDefault();
    setAppliedSearch(search.trim());
    setPage(1);
  };

  const resetFilters = () => {
    setSearch("");
    setAppliedSearch("");
    setResult("");
    setFrom("");
    setTo("");
    setPage(1);
  };

  const totalPages = Math.max(1, Math.ceil(total / pageSize));

  return <div className="admin-shell login-records-shell">
    <div className="admin-heading">
      <SectionLabel>QUANTFOLD ADMIN · LOGIN HISTORY</SectionLabel>
      <h1>用户登录记录</h1>
      <p>查看成功和失败的登录尝试，可按邮箱、IP、客户端或时间筛选。</p>
    </div>

    {!isAuthenticated && <div className="admin-message">请先<Link to="/account">登录</Link>后访问登录记录。</div>}
    {isAuthenticated && !canManage && <div className="admin-message">当前账户没有日志管理权限。</div>}

    {canManage && <>
      {error && <div className="inline-error admin-feedback">{error}</div>}
      <div className="orders-admin-stats">
        <div className="stat-card">
          <span>今日成功登录用户（北京时间去重）</span>
          <strong>{todayLoginUsers.toLocaleString("zh-CN")}</strong>
        </div>
      </div>
      <div className="login-records-toolbar">
        <form className="orders-admin-search" onSubmit={submitSearch}>
          <input
            type="search"
            value={search}
            onChange={(event) => setSearch(event.target.value)}
            placeholder="搜索邮箱、IP 或客户端…"
            aria-label="搜索登录记录"
          />
          <button type="submit" className="button button-outline" disabled={busy}>搜索</button>
        </form>
        <div className="login-records-filters">
          <label>结果
            <select value={result} onChange={(event) => { setResult(event.target.value); setPage(1); }}>
              <option value="">全部</option>
              <option value="success">成功</option>
              <option value="failed">失败</option>
            </select>
          </label>
          <label>开始日期<input type="date" value={from} onChange={(event) => { setFrom(event.target.value); setPage(1); }} /></label>
          <label>结束日期<input type="date" value={to} onChange={(event) => { setTo(event.target.value); setPage(1); }} /></label>
          <button type="button" className="button button-outline" onClick={resetFilters}>重置</button>
        </div>
      </div>

      <div className="login-records-summary">
        <span>匹配 <strong>{total.toLocaleString("zh-CN")}</strong> 条登录记录</span>
        <label>每页
          <select value={pageSize} onChange={(event) => { setPageSize(Number(event.target.value)); setPage(1); }} disabled={busy}>
            {PAGE_SIZE_OPTIONS.map((size) => <option value={size} key={size}>{size}</option>)}
          </select>
        </label>
      </div>

      {busy && records.length === 0 && <div className="admin-loading">正在加载登录记录…</div>}
      {!busy && records.length === 0 && !error && <div className="empty-state">没有符合条件的登录记录。</div>}

      {records.length > 0 && <>
        <div className="table-scroll login-records-table">
          <table className="data-table">
            <thead><tr><th>时间</th><th>用户邮箱</th><th>结果</th><th>来源 IP</th><th>客户端</th></tr></thead>
            <tbody>{records.map((record) => <tr key={record.id}>
              <td className="order-time-cell">{formatTime(record.requestedAtUtc)}</td>
              <td>{record.email || "未知邮箱"}</td>
              <td><span className={record.succeeded ? "login-result is-success" : "login-result is-failed"}>
                {record.succeeded ? "成功" : `失败 (${record.statusCode})`}
              </span></td>
              <td className="order-time-cell">{record.clientIp || "—"}</td>
              <td className="login-client-cell" title={record.userAgent || ""}>{record.userAgent || "—"}</td>
            </tr>)}</tbody>
          </table>
        </div>
        <div className="login-records-cards">
          {records.map((record) => <article className="login-record-card" key={record.id}>
            <div className="login-record-card-head">
              <strong>{record.email || "未知邮箱"}</strong>
              <span className={record.succeeded ? "login-result is-success" : "login-result is-failed"}>
                {record.succeeded ? "成功" : `失败 (${record.statusCode})`}
              </span>
            </div>
            <time>{formatTime(record.requestedAtUtc)}</time>
            <span>IP：{record.clientIp || "—"}</span>
            <small>{record.userAgent || "未知客户端"}</small>
          </article>)}
        </div>
        <div className="admin-pagination">
          <span className="admin-pagination-info">第 {page} / {totalPages} 页 · 共 {total} 条记录</span>
          <div className="admin-pagination-controls">
            <button type="button" className="button button-outline" onClick={() => setPage((value) => Math.max(1, value - 1))} disabled={page <= 1 || busy}>上一页</button>
            <button type="button" className="button button-outline" onClick={() => setPage((value) => Math.min(totalPages, value + 1))} disabled={page >= totalPages || busy}>下一页</button>
          </div>
        </div>
      </>}
    </>}
  </div>;
}
