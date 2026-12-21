import { Link } from "react-router-dom";
import { useAuth } from "../app-context";
import { SectionLabel } from "../site-layout";
import { useMyTickets } from "../hooks/use-my-tickets";
import { formatTime } from "../lib/format";
import { TICKET_STATUS_LABELS, TICKET_TYPE_LABELS } from "../lib/tickets";

/** 会员中心「我的工单」：展示当前账户提交的全部客服/定制数据工单。 */
export default function MyTicketsPage() {
  const { accountEmail, isAuthenticated } = useAuth();
  const query = useMyTickets(accountEmail ?? null, isAuthenticated);
  const tickets = query.data ?? [];

  if (!isAuthenticated) {
    return <main className="member-page tickets-page">
      <SectionLabel>MEMBER CENTER · TICKETS</SectionLabel>
      <h1>我的工单</h1>
      <div className="empty-state orders-guest">登录后可查看工单记录。<Link to="/login?next=%2Fmy-tickets">去登录 ↗</Link></div>
    </main>;
  }

  return <main className="member-page tickets-page">
    <SectionLabel>MEMBER CENTER · TICKETS</SectionLabel>
    <h1>我的工单</h1>
    <p className="orders-lead">查看你提交的客服工单与定制数据需求，以及当前处理状态。</p>

    {query.isLoading && <div className="loading-row">正在加载工单…</div>}
    {query.isError && <div className="inline-error" role="alert">{(query.error as Error)?.message ?? "工单加载失败。"}</div>}
    {!query.isLoading && !query.isError && tickets.length === 0 && (
      <div className="empty-state">还没有工单。<Link to="/support">去联系客服 ↗</Link></div>
    )}

    {!query.isLoading && !query.isError && tickets.length > 0 && (
      <div className="member-ticket-list">
        {tickets.map((ticket) => <article className="member-ticket-item" key={ticket.id}>
          <div className="ticket-item-top">
            <span className="market-chip">{TICKET_TYPE_LABELS[ticket.type] ?? ticket.type}</span>
            <span className="ticket-status">{TICKET_STATUS_LABELS[ticket.status] ?? ticket.status}</span>
          </div>
          <h3>#{ticket.id} · {ticket.subject}</h3>
          <p>{ticket.message}</p>
          <time dateTime={ticket.createdAtUtc}>{formatTime(ticket.createdAtUtc)}</time>
        </article>)}
      </div>
    )}
  </main>;
}
