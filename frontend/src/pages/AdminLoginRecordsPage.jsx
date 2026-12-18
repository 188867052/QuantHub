import { useState } from "react";
import { useAuth } from "../app-context.jsx";
import { SectionLabel } from "../site-layout.jsx";
import { formatTime } from "../lib/format.js";
import { AdminFeedback, AdminPagination, AdminPermissionNotice, AdminSearchForm, StatCards } from "../components/admin-ui.jsx";
import { useAdminList } from "../hooks/use-admin-list.js";

const PAGE_SIZE_OPTIONS = [20, 50, 100];

export default function AdminLoginRecordsPage() {
  const { isAuthenticated, hasPermission } = useAuth();
  const canManage = isAuthenticated && hasPermission("logs.manage");
  const [result, setResult] = useState("");
  const [from, setFrom] = useState("");
  const [to, setTo] = useState("");
  const list = useAdminList({
    path: "/admin/login-records",
    enabled: canManage,
    filters: { result, from, to }
  });
  const { items: records, total, page, pageSize, totalPages, search, setSearch, submitSearch, setPage, setPageSize, busy, error } = list;
  const todayLoginUsers = list.data?.todayLoginUsers ?? 0;

  const resetFilters = () => {
    setSearch("");
    submitSearch("");
    setResult("");
    setFrom("");
    setTo("");
    setPage(1);
  };

  return <div className="admin-shell login-records-shell">
    <div className="admin-heading">
      <SectionLabel>QUANTFOLD ADMIN · LOGIN HISTORY</SectionLabel>
      <h1>用户登录记录</h1>
      <p>查看成功和失败的登录尝试，可按邮箱、IP、客户端或时间筛选。</p>
    </div>

    <AdminPermissionNotice signedIn={isAuthenticated} allowed={canManage} feature="登录记录"
      deniedText="当前账户没有日志管理权限。" />

    {canManage && <>
      <AdminFeedback error={error} />
      <StatCards items={[{ label: "今日成功登录用户（北京时间去重）", value: todayLoginUsers.toLocaleString("zh-CN") }]} />
      <div className="login-records-toolbar">
        <AdminSearchForm value={search} onChange={setSearch} onSubmit={submitSearch}
          placeholder="搜索邮箱、IP 或客户端…" inputLabel="搜索登录记录" busy={busy} />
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
          <select value={pageSize} onChange={(event) => setPageSize(Number(event.target.value))} disabled={busy}>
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
        <AdminPagination info={`第 ${page} / ${totalPages} 页 · 共 ${total} 条记录`}
          page={page} totalPages={totalPages} busy={busy} onPageChange={setPage} />
      </>}
    </>}
  </div>;
}
