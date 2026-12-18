import { useState } from "react";
import { Link } from "react-router-dom";
import { apiRequest } from "../api.js";
import { useAuth } from "../app-context.jsx";
import { SectionLabel } from "../site-layout.jsx";
import { formatCount } from "../lib/format.js";
import { AdminFeedback, AdminPagination } from "../components/admin-ui.jsx";
import { useAdminList } from "../hooks/use-admin-list.js";

const ticketStatuses = [
  ["Submitted", "待处理"],
  ["InProgress", "处理中"],
  ["Resolved", "已解决"],
  ["Closed", "已关闭"]
];

export default function AdminTicketsPage() {
  const { isAuthenticated, hasPermission } = useAuth();
  const canManageTickets = isAuthenticated && hasPermission("tickets.manage");
  const [notice, setNotice] = useState("");
  const list = useAdminList({ path: "/admin/tickets", enabled: canManageTickets });
  const { items: tickets, total, page, pageSize, totalPages, setPage, setPageSize, busy, error, setError, mutate } = list;

  const updateTicketStatus = async (ticketId, status) => {
    setError("");
    setNotice("");
    try {
      await apiRequest(`/admin/tickets/${ticketId}/status`, {
        method: "PATCH",
        body: JSON.stringify({ status })
      });
      mutate((previous) => ({
        ...previous,
        items: previous.items.map((ticket) => ticket.id === ticketId ? { ...ticket, status } : ticket)
      }));
      setNotice("工单状态已更新。");
    } catch (requestError) {
      setError(requestError.message);
    }
  };

  return (
    <div className="admin-shell">
      <div className="admin-heading">
        <SectionLabel>QUANTFOLD ADMIN · TICKETS</SectionLabel>
        <h1>客户工单</h1>
        <p>查看并处理客户工单。</p>
      </div>
      {!isAuthenticated && <div className="admin-message">请先<Link to="/account">登录</Link>后访问。</div>}
      {isAuthenticated && !canManageTickets && <div className="admin-message">当前账户没有工单管理权限。</div>}
      {canManageTickets && <>
        <AdminFeedback error={error} notice={notice} />

        <section className="admin-panel">
          <div className="admin-panel-heading"><div /><span className="admin-count">共 {total.toLocaleString("zh-CN")} 条</span></div>
          {busy && tickets.length === 0 && <div className="admin-loading">正在加载工单…</div>}
          {!busy && tickets.length === 0 && <p className="admin-empty">目前没有客户工单。</p>}
          <div className="admin-ticket-list">
            {tickets.map((ticket) => <article className="admin-ticket-card" key={ticket.id}>
              <div className="admin-ticket-top"><div><span className="admin-ticket-type">{ticket.type === "CustomData" ? "定制数据" : "客服咨询"}</span><h3>{ticket.subject}</h3></div><time>{new Date(ticket.createdAtUtc).toLocaleString("zh-CN")}</time></div>
              <p className="admin-ticket-owner">{ticket.userEmail}</p>
              <p className="admin-ticket-message">{ticket.message}</p>
              {(ticket.market || ticket.symbols || ticket.frequency) && <div className="admin-ticket-meta">
                {ticket.market && <span>市场：{ticket.market}</span>}
                {ticket.symbols && <span>标的：{ticket.symbols}</span>}
                {ticket.frequency && <span>频率：{ticket.frequency}</span>}
                {ticket.dateFrom && <span>起始：{ticket.dateFrom}</span>}
                {ticket.dateTo && <span>结束：{ticket.dateTo}</span>}
              </div>}
              <label className="admin-status">工单状态
                <select value={ticket.status} onChange={(event) => updateTicketStatus(ticket.id, event.target.value)}>
                  {ticketStatuses.map(([value, label]) => <option value={value} key={value}>{label}</option>)}
                </select>
              </label>
            </article>)}
          </div>
          {total > 0 && <AdminPagination
            info={`第 ${page} / ${totalPages} 页 · 共 ${formatCount(total)} 条工单`}
            page={page}
            totalPages={totalPages}
            busy={busy}
            onPageChange={setPage}
            pageSize={pageSize}
            onPageSizeChange={(size) => { setPageSize(size); setPage(1); }}
          />}
        </section>
      </>}
    </div>
  );
}
